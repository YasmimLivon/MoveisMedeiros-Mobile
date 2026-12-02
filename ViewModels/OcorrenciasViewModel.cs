using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;
using MoveisMedeirosMobile.Models;
using MoveisMedeirosMobile.Services;

namespace MoveisMedeirosMobile.ViewModels
{
    public class OcorrenciasViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _api;
        private readonly SessaoService _sessao;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<OcorrenciaItem> OcorrenciasPendentes { get; } = new();
        public ObservableCollection<MontadorDto> Montadores { get; } = new();
        public List<string> VeiculosDisponiveis { get; } = new() { "TWO382 - Fiorino Carga", "BRA2E19 - HR Baú", "MED001 - Strada Apoio", "Veículo Próprio" };

        private int _obraIdFiltro;
        public int ObraIdFiltro
        {
            get => _obraIdFiltro;
            set
            {
                _obraIdFiltro = value;
                OnPropertyChanged();
                if (OcorrenciasPendentes.Count > 0 && _obraIdFiltro > 0)
                {
                    var daObra = OcorrenciasPendentes.FirstOrDefault(o => o.ObraId == _obraIdFiltro);
                    if (daObra != null)
                        OcorrenciaSelecionada = daObra;
                }
            }
        }

        private OcorrenciaItem? _ocorrenciaSelecionada;
        public OcorrenciaItem? OcorrenciaSelecionada
        {
            get => _ocorrenciaSelecionada;
            set
            {
                _ocorrenciaSelecionada = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TemOcorrenciaSelecionada));
                OnPropertyChanged(nameof(SemOcorrencias));
            }
        }

        public bool TemOcorrenciaSelecionada => OcorrenciaSelecionada != null;
        public bool SemOcorrencias => OcorrenciaSelecionada == null && !Carregando;

        private MontadorDto? _responsavelSelecionado;
        public MontadorDto? ResponsavelSelecionado
        {
            get => _responsavelSelecionado;
            set { _responsavelSelecionado = value; OnPropertyChanged(); }
        }

        private DateTime _prazoExecucao = DateTime.Today;
        public DateTime PrazoExecucao
        {
            get => _prazoExecucao;
            set { _prazoExecucao = value; OnPropertyChanged(); }
        }

        private string _veiculoSelecionado = "TWO382 - Fiorino Carga";
        public string VeiculoSelecionado
        {
            get => _veiculoSelecionado;
            set { _veiculoSelecionado = value; OnPropertyChanged(); }
        }

        private string _fotoServicoCorrigidoLocal = string.Empty;
        public string FotoServicoCorrigidoLocal
        {
            get => _fotoServicoCorrigidoLocal;
            set
            {
                _fotoServicoCorrigidoLocal = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TemFotoCorrigida));
            }
        }
        public bool TemFotoCorrigida => !string.IsNullOrWhiteSpace(FotoServicoCorrigidoLocal);
        private string _fotoServicoCorrigidoBase64 = string.Empty;

        private string _descricaoFeito = string.Empty;
        public string DescricaoFeito
        {
            get => _descricaoFeito;
            set { _descricaoFeito = value; OnPropertyChanged(); }
        }

        private bool _carregando;
        public bool Carregando
        {
            get => _carregando;
            set
            {
                _carregando = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SemOcorrencias));
            }
        }

        public ICommand CarregarCommand { get; }
        public ICommand VoltarObrasCommand { get; }
        public ICommand SairCommand { get; }
        public ICommand CapturarFotoCorrecaoCommand { get; }
        public ICommand EnviarFeedbackCommand { get; }

        public OcorrenciasViewModel(ApiService api, SessaoService sessao)
        {
            _api = api;
            _sessao = sessao;

            CarregarCommand = new Command(async () => await CarregarDadosAsync());
            VoltarObrasCommand = new Command(async () =>
            {
                if (ObraIdFiltro > 0)
                {
                    ObraIdFiltro = 0;
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Shell.Current.GoToAsync("//obras");
                }
            });
            SairCommand = new Command(async () => await SairAsync());
            CapturarFotoCorrecaoCommand = new Command(async () => await CapturarFotoCorrecaoAsync());
            EnviarFeedbackCommand = new Command(async () => await EnviarFeedbackAsync());
        }

        public async Task CarregarDadosAsync()
        {
            if (Carregando) return;
            Carregando = true;

            try
            {
                var ocorrenciasJson = await _api.ObterOcorrenciasAsync();
                var obras = await _api.ObterObrasAsync();
                var montadores = await _api.ObterMontadoresAsync();

                Montadores.Clear();
                foreach (var m in montadores) Montadores.Add(m);
                if (Montadores.Count > 0 && ResponsavelSelecionado == null)
                    ResponsavelSelecionado = Montadores[0];

                OcorrenciasPendentes.Clear();
                foreach (var el in ocorrenciasJson)
                {
                    bool resolvida = el.TryGetProperty("resolvida", out var resProp) && resProp.GetBoolean();
                    if (resolvida) continue;

                    int id = el.TryGetProperty("id", out var idProp) ? idProp.GetInt32() : 0;
                    int obraId = el.TryGetProperty("obraId", out var obProp) ? obProp.GetInt32() : 0;
                    string local = el.TryGetProperty("local", out var locProp) ? (locProp.GetString() ?? "Ambiente não especificado") : "Ambiente não especificado";
                    string desc = el.TryGetProperty("descricao", out var descProp) ? (descProp.GetString() ?? "") : "";
                    string prazo = el.TryGetProperty("prazo", out var przProp) ? (przProp.GetString() ?? "") : "";

                    var obraRelacionada = obras.FirstOrDefault(o => o.Id == obraId);
                    string nomeObra = obraRelacionada != null
                        ? $"{obraRelacionada.NomeClienteExibicao} • #MED-{obraRelacionada.Codigo}"
                        : $"Obra #{obraId}";

                    OcorrenciasPendentes.Add(new OcorrenciaItem
                    {
                        Id = id,
                        ObraId = obraId,
                        TituloObra = nomeObra,
                        TagAvaria = $"Foto da Avaria #BD{id:00}-01",
                        PontoLocal = local,
                        DescricaoFalha = desc,
                        AutorTexto = obraRelacionada?.Montador?.Nome ?? "Montador de Campo",
                        PrazoTexto = string.IsNullOrWhiteSpace(prazo) ? "Urgente" : $"Prazo: {prazo}"
                    });
                }

                OcorrenciaSelecionada = ObraIdFiltro > 0
                    ? OcorrenciasPendentes.FirstOrDefault(o => o.ObraId == ObraIdFiltro) ?? OcorrenciasPendentes.FirstOrDefault()
                    : OcorrenciasPendentes.FirstOrDefault();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", $"Falha ao carregar ocorrências: {ex.Message}", "OK");
            }
            finally
            {
                Carregando = false;
            }
        }

        private async Task CapturarFotoCorrecaoAsync()
        {
            string escolha = await Shell.Current.DisplayActionSheetAsync("Foto do Serviço Corrigido", "Cancelar", null, "Tirar Foto Agora", "Escolher da Galeria");
            FileResult? foto = null;

            try
            {
                if (escolha == "Tirar Foto Agora" && MediaPicker.Default.IsCaptureSupported)
                    foto = await MediaPicker.Default.CapturePhotoAsync();
                else if (escolha == "Escolher da Galeria")
                    foto = await MediaPicker.Default.PickPhotoAsync();

                if (foto == null) return;

                using var stream = await foto.OpenReadAsync();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);

                FotoServicoCorrigidoLocal = foto.FullPath;
                _fotoServicoCorrigidoBase64 = $"data:image/jpeg;base64,{Convert.ToBase64String(ms.ToArray())}";
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Foto", $"Não foi possível anexar a imagem: {ex.Message}", "OK");
            }
        }

        private async Task EnviarFeedbackAsync()
        {
            if (Carregando || OcorrenciaSelecionada == null) return;

            if (string.IsNullOrWhiteSpace(DescricaoFeito))
            {
                await Shell.Current.DisplayAlertAsync("Campo Obrigatório", "Descreva o serviço que foi corrigido antes de enviar.", "OK");
                return;
            }

            Carregando = true;
            try
            {
                string acaoCompleta = $"[{VeiculoSelecionado}] {DescricaoFeito.Trim()}";

                var dto = new ResolucaoOcorrenciaDto
                {
                    OcorrenciaId = OcorrenciaSelecionada.Id,
                    MontadorId = ResponsavelSelecionado?.Id ?? (_sessao.MontadorId ?? _sessao.UsuarioId),
                    AcaoTomada = acaoCompleta,
                    PrazoResolucao = DateOnly.FromDateTime(PrazoExecucao),
                    Status = "Concluído",
                    DataResolucao = DateTime.Now,
                    FotoResolucao = _fotoServicoCorrigidoBase64
                };

                bool resolveu = await _api.ResolverOcorrenciaAsync(dto);
                await _api.SolucionarOcorrenciaAsync(OcorrenciaSelecionada.Id);

                if (resolveu)
                {
                    await Shell.Current.DisplayAlertAsync("Ocorrência Solucionada", "Feedback enviado e status atualizado para Concluído!", "OK");
                    DescricaoFeito = string.Empty;
                    FotoServicoCorrigidoLocal = string.Empty;
                    _fotoServicoCorrigidoBase64 = string.Empty;

                    if (ObraIdFiltro > 0)
                    {
                        ObraIdFiltro = 0;
                        await Shell.Current.GoToAsync("..");
                    }
                    else
                    {
                        await CarregarDadosAsync();
                    }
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

    public class OcorrenciaItem
    {
        public int Id { get; set; }
        public int ObraId { get; set; }
        public string TituloObra { get; set; } = string.Empty;
        public string TagAvaria { get; set; } = string.Empty;
        public string PontoLocal { get; set; } = string.Empty;
        public string DescricaoFalha { get; set; } = string.Empty;
        public string AutorTexto { get; set; } = string.Empty;
        public string PrazoTexto { get; set; } = string.Empty;
        public string ResumoPicker => $"#{Id} - {PontoLocal} ({TituloObra})";
    }
}