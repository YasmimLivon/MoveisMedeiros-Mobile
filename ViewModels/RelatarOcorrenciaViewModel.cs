using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MoveisMedeirosMobile.Models;
using MoveisMedeirosMobile.Services;

namespace MoveisMedeirosMobile.ViewModels
{
    public class RelatarOcorrenciaViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _api;
        private readonly SessaoService _sessao;

        public event PropertyChangedEventHandler? PropertyChanged;

        private int _obraId;
        public int ObraId { get => _obraId; set { _obraId = value; OnPropertyChanged(); } }

        private string _clienteNome = "Carregando...";
        public string ClienteNome { get => _clienteNome; set { _clienteNome = value; OnPropertyChanged(); } }

        private string _endereco = "-";
        public string Endereco { get => _endereco; set { _endereco = value; OnPropertyChanged(); } }

        private string _pontoLocal = string.Empty;
        public string PontoLocal { get => _pontoLocal; set { _pontoLocal = value; OnPropertyChanged(); } }

        private string _descricao = string.Empty;
        public string Descricao
        {
            get => _descricao;
            set
            {
                _descricao = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ContadorCaracteres));
            }
        }

        public string ContadorCaracteres => $"{Descricao?.Length ?? 0} caract.";

        public ObservableCollection<FotoItem> FotosProblema { get; } = new();

        private bool _carregando;
        public bool Carregando { get => _carregando; set { _carregando = value; OnPropertyChanged(); } }

        public ICommand VoltarCommand { get; }
        public ICommand SairCommand { get; }
        public ICommand TirarFotoCommand { get; }
        public ICommand RemoverFotoCommand { get; }
        public ICommand EnviarNotificacaoCommand { get; }

        public RelatarOcorrenciaViewModel(ApiService api, SessaoService sessao)
        {
            _api = api;
            _sessao = sessao;

            VoltarCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
            SairCommand = new Command(async () => await SairAsync());
            TirarFotoCommand = new Command(async () => await TirarFotoAsync());
            RemoverFotoCommand = new Command<FotoItem>(f => { if (f != null) FotosProblema.Remove(f); });
            EnviarNotificacaoCommand = new Command(async () => await EnviarNotificacaoAsync());
        }

        public async Task CarregarObraAsync(int obraId)
        {
            if (obraId <= 0) return;
            ObraId = obraId;
            try
            {
                var obra = await _api.ObterObraPorIdAsync(obraId);
                if (obra != null)
                {
                    ClienteNome = obra.NomeClienteExibicao;
                    Endereco = obra.Cliente?.Endereco ?? "Endereço não informado";
                }
            }
            catch { }
        }

        private async Task TirarFotoAsync()
        {
            string escolha = await Shell.Current.DisplayActionSheetAsync("Evidência Fotográfica", "Cancelar", null, "Tirar Foto do Problema", "Escolher da Galeria");
            FileResult? foto = null;

            try
            {
                if (escolha == "Tirar Foto do Problema" && MediaPicker.Default.IsCaptureSupported)
                    foto = await MediaPicker.Default.CapturePhotoAsync();
                else if (escolha == "Escolher da Galeria")
                    foto = await MediaPicker.Default.PickPhotoAsync();

                if (foto == null) return;

                using var stream = await foto.OpenReadAsync();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                string base64 = $"data:image/jpeg;base64,{Convert.ToBase64String(ms.ToArray())}";

                FotosProblema.Add(new FotoItem
                {
                    CaminhoLocal = foto.FullPath,
                    Base64 = base64,
                    HoraFormatada = $"Hoje, {DateTime.Now:HH:mm}"
                });
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Câmera", $"Não foi possível anexar a foto: {ex.Message}", "OK");
            }
        }

        private async Task EnviarNotificacaoAsync()
        {
            if (Carregando) return;

            if (string.IsNullOrWhiteSpace(PontoLocal))
            {
                await Shell.Current.DisplayAlertAsync("Atenção", "Informe o Ponto / Local Identificado da ocorrência.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Descricao))
            {
                await Shell.Current.DisplayAlertAsync("Atenção", "Descreva detalhadamente o problema encontrado.", "OK");
                return;
            }

            Carregando = true;
            try
            {
                var dto = new CriarOcorrenciaDto
                {
                    ObraId = ObraId,
                    MontadorId = _sessao.MontadorId ?? _sessao.UsuarioId,
                    Foto = FotosProblema.FirstOrDefault()?.Base64 ?? string.Empty,
                    Local = PontoLocal.Trim(),
                    Descricao = Descricao.Trim(),
                    Prazo = DateTime.Now.AddDays(2).ToString("yyyy-MM-dd"),
                    Resolvida = false
                };

                bool sucesso = await _api.CriarOcorrenciaAsync(dto);
                if (sucesso)
                {
                    await Shell.Current.DisplayAlertAsync("Notificação Enviada", "A ocorrência foi registrada e o responsável foi notificado!", "OK");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Erro", _api.UltimoErro, "OK");
                }
            }
            finally
            {
                Carregando = false;
            }
        }

        private async Task SairAsync()
        {
            bool confirmar = await Shell.Current.DisplayAlertAsync("Sair", "Deseja encerrar sua sessão?", "Sim", "Cancelar");
            if (confirmar)
            {
                _sessao.EncerrarSessao();
                await Shell.Current.GoToAsync("//login");
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}