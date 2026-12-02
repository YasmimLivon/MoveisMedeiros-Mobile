using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MoveisMedeirosMobile.Models;
using MoveisMedeirosMobile.Services;
using MoveisMedeirosMobile.Views;

namespace MoveisMedeirosMobile.ViewModels
{
    public class ObrasViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _api;
        private readonly SessaoService _sessao;
        private List<ObraDto> _todasObrasCache = new();

        public event PropertyChangedEventHandler? PropertyChanged;

        private string _textoBusca = string.Empty;
        public string TextoBusca
        {
            get => _textoBusca;
            set
            {
                _textoBusca = value;
                OnPropertyChanged();
                AplicarFiltros();
            }
        }

        private string _filtroAtual = "Todas";
        public string FiltroAtual
        {
            get => _filtroAtual;
            set
            {
                _filtroAtual = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FiltroTodasAtivo));
                OnPropertyChanged(nameof(FiltroAndamentoAtivo));
                OnPropertyChanged(nameof(FiltroOcorrenciaAtivo));
                AplicarFiltros();
            }
        }

        public bool FiltroTodasAtivo => FiltroAtual == "Todas";
        public bool FiltroAndamentoAtivo => FiltroAtual == "Em Andamento";
        public bool FiltroOcorrenciaAtivo => FiltroAtual == "Com Ocorrência";

        private int _contagemTodas;
        public int ContagemTodas
        {
            get => _contagemTodas;
            set { _contagemTodas = value; OnPropertyChanged(); }
        }

        private int _contagemAndamento;
        public int ContagemAndamento
        {
            get => _contagemAndamento;
            set { _contagemAndamento = value; OnPropertyChanged(); }
        }

        private int _contagemOcorrencia;
        public int ContagemOcorrencia
        {
            get => _contagemOcorrencia;
            set { _contagemOcorrencia = value; OnPropertyChanged(); }
        }

        private bool _carregando;
        public bool Carregando
        {
            get => _carregando;
            set { _carregando = value; OnPropertyChanged(); }
        }

        public bool EhEscritorio => _sessao.EhEscritorio;
        public ObservableCollection<ObraCardItem> ObrasFiltradas { get; } = new();

        public ICommand CarregarObrasCommand { get; }
        public ICommand SelecionarFiltroCommand { get; }
        public ICommand NovaObraClienteCommand { get; }
        public ICommand AbrirDetalhesObraCommand { get; }
        public ICommand SairCommand { get; }

        public ObrasViewModel(ApiService api, SessaoService sessao)
        {
            _api = api;
            _sessao = sessao;

            CarregarObrasCommand = new Command(async () => await CarregarObrasAsync());
            SelecionarFiltroCommand = new Command<string>(filtro => FiltroAtual = filtro);
            NovaObraClienteCommand = new Command(async () => await NovaObraClienteAsync());
            AbrirDetalhesObraCommand = new Command<ObraCardItem>(async obra => await AbrirDetalhesObraAsync(obra));
            SairCommand = new Command(async () => await SairAsync());
        }

        public async Task CarregarObrasAsync()
        {
            if (Carregando) return;
            Carregando = true;
            OnPropertyChanged(nameof(EhEscritorio));

            try
            {
                _todasObrasCache = await _api.ObterObrasAsync();

                ContagemTodas = _todasObrasCache.Count;
                ContagemOcorrencia = _todasObrasCache.Count(o => o.TemOcorrencia);
                ContagemAndamento = _todasObrasCache.Count(o => !o.TemOcorrencia &&
                    !string.Equals(o.Status, "Concluída", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(o.Status, "Concluida", StringComparison.OrdinalIgnoreCase));

                AplicarFiltros();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", $"Não foi possível carregar as obras: {ex.Message}", "OK");
            }
            finally
            {
                Carregando = false;
            }
        }

        private void AplicarFiltros()
        {
            IEnumerable<ObraDto> query = _todasObrasCache;

            if (FiltroAtual == "Em Andamento")
            {
                query = query.Where(o => !o.TemOcorrencia &&
                    !string.Equals(o.Status, "Concluída", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(o.Status, "Concluida", StringComparison.OrdinalIgnoreCase));
            }
            else if (FiltroAtual == "Com Ocorrência")
            {
                query = query.Where(o => o.TemOcorrencia);
            }

            if (!string.IsNullOrWhiteSpace(TextoBusca))
            {
                var termo = TextoBusca.Trim().ToLowerInvariant();
                query = query.Where(o =>
                    (o.Cliente?.Nome?.ToLowerInvariant().Contains(termo) ?? false) ||
                    (o.Cliente?.Endereco?.ToLowerInvariant().Contains(termo) ?? false) ||
                    o.Codigo.ToString().Contains(termo));
            }

            ObrasFiltradas.Clear();
            foreach (var o in query)
            {
                string telefone = !string.IsNullOrWhiteSpace(o.Cliente?.Telefone) ? o.Cliente.Telefone : "Sem telefone";
                string responsavel = !string.IsNullOrWhiteSpace(o.Montador?.Nome) ? o.Montador.Nome : $"Arq. #{o.ArquitetoId}";

                ObrasFiltradas.Add(new ObraCardItem
                {
                    Id = o.Id,
                    CodigoFormatado = $"LOTE #MED-{o.Codigo}",
                    TituloObra = o.NomeClienteExibicao,
                    TelefoneEArquiteto = $"{telefone} • {responsavel}",
                    Endereco = o.Cliente?.Endereco ?? "Endereço não informado",
                    StatusTexto = o.TemOcorrencia ? "● Com Ocorrência" : "● Em Andamento",
                    CorBordaLateral = o.TemOcorrencia ? "#B91C1C" : "#15803D",
                    CorBadgeFundo = o.TemOcorrencia ? "#FEE2E2" : "#DCFCE7",
                    CorBadgeTexto = o.TemOcorrencia ? "#B91C1C" : "#15803D",
                    TextoBotaoAcao = _sessao.EhEscritorio ? "📄 Ver Detalhes / Anexar PDF" : "📄 Ver Detalhes / Iniciar PDF"
                });
            }
        }

        private async Task NovaObraClienteAsync()
        {
            if (!_sessao.EhEscritorio) return;
            await Shell.Current.GoToAsync(nameof(CadastrosPage));
        }

        private async Task AbrirDetalhesObraAsync(ObraCardItem obra)
        {
            if (obra == null) return;
            await Shell.Current.GoToAsync($"{nameof(ItensObraPage)}?obraId={obra.Id}");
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