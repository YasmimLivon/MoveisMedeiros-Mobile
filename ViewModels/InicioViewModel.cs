using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;
using MoveisMedeirosMobile.Models;
using MoveisMedeirosMobile.Services;
using MoveisMedeirosMobile.Views;

namespace MoveisMedeirosMobile.ViewModels
{
    public class InicioViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _api;
        private readonly SessaoService _sessao;

        public event PropertyChangedEventHandler? PropertyChanged;

        private int _totalObras;
        public int TotalObras
        {
            get => _totalObras;
            set { _totalObras = value; OnPropertyChanged(); }
        }

        private int _obrasEmAndamento;
        public int ObrasEmAndamento
        {
            get => _obrasEmAndamento;
            set { _obrasEmAndamento = value; OnPropertyChanged(); }
        }

        private int _obrasConcluidas;
        public int ObrasConcluidas
        {
            get => _obrasConcluidas;
            set { _obrasConcluidas = value; OnPropertyChanged(); }
        }

        private int _totalOcorrencias;
        public int TotalOcorrencias
        {
            get => _totalOcorrencias;
            set { _totalOcorrencias = value; OnPropertyChanged(); }
        }

        private bool _carregando;
        public bool Carregando
        {
            get => _carregando;
            set { _carregando = value; OnPropertyChanged(); }
        }

        public bool EhEscritorio => _sessao.EhEscritorio;
        public string SubtituloBoasVindas => _sessao.EhEscritorio
            ? "Gerencie todas as obras e equipes em tempo real"
            : "Acompanhe o andamento das suas montagens";

        public ObservableCollection<ObraCardItem> ObrasRecentes { get; } = new();

        public ICommand CarregarDadosCommand { get; }
        public ICommand NovaObraClienteCommand { get; }
        public ICommand VerTodasObrasCommand { get; }
        public ICommand AbrirDetalhesObraCommand { get; }
        public ICommand SairCommand { get; }

        public InicioViewModel(ApiService api, SessaoService sessao)
        {
            _api = api;
            _sessao = sessao;

            CarregarDadosCommand = new Command(async () => await CarregarDadosAsync());
            NovaObraClienteCommand = new Command(async () => await NovaObraClienteAsync());
            VerTodasObrasCommand = new Command(async () => await VerTodasObrasAsync());
            AbrirDetalhesObraCommand = new Command<ObraCardItem>(async (obra) => await AbrirDetalhesObraAsync(obra));
            SairCommand = new Command(async () => await SairAsync());
        }

        private bool EhObraConcluida(ObraDto obra) =>
            _sessao.ObrasConcluidasLocalmente.Contains(obra.Id) ||
            string.Equals(obra.Status, "Concluída", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(obra.Status, "Concluida", StringComparison.OrdinalIgnoreCase);

        public async Task CarregarDadosAsync()
        {
            if (Carregando) return;
            Carregando = true;
            OnPropertyChanged(nameof(EhEscritorio));
            OnPropertyChanged(nameof(SubtituloBoasVindas));

            try
            {
                var obras = await _api.ObterObrasAsync();
                var ocorrenciasJson = await _api.ObterOcorrenciasAsync();

                var idsObrasValidas = obras.Select(o => o.Id).ToHashSet();

                var ocorrenciasAbertas = ocorrenciasJson
                    .Where(el =>
                    {
                        bool resolvida = false;
                        int obraId = 0;
                        int ocorrenciaId = 0;

                        foreach (var prop in el.EnumerateObject())
                        {
                            if (prop.Name.Equals("resolvida", StringComparison.OrdinalIgnoreCase) &&
                                prop.Value.ValueKind == JsonValueKind.True)
                            {
                                resolvida = true;
                            }
                            else if (prop.Name.Equals("obraId", StringComparison.OrdinalIgnoreCase) &&
                                     prop.Value.ValueKind == JsonValueKind.Number)
                            {
                                obraId = prop.Value.GetInt32();
                            }
                            else if (prop.Name.Equals("id", StringComparison.OrdinalIgnoreCase) &&
                                     prop.Value.ValueKind == JsonValueKind.Number)
                            {
                                ocorrenciaId = prop.Value.GetInt32();
                            }
                        }

                        if (resolvida) return false;
                        if (ocorrenciaId > 0 && _sessao.OcorrenciasResolvidasLocalmente.Contains(ocorrenciaId)) return false;
                        if (obraId > 0 && _sessao.ObrasConcluidasLocalmente.Contains(obraId)) return false;
                        if (obraId > 0 && !idsObrasValidas.Contains(obraId)) return false;

                        return true;
                    })
                    .ToList();

                var obrasComOcorrenciaAberta = new HashSet<int>();
                foreach (var el in ocorrenciasAbertas)
                {
                    foreach (var prop in el.EnumerateObject())
                    {
                        if (prop.Name.Equals("obraId", StringComparison.OrdinalIgnoreCase) &&
                            prop.Value.ValueKind == JsonValueKind.Number)
                        {
                            obrasComOcorrenciaAberta.Add(prop.Value.GetInt32());
                        }
                    }
                }

                if (ocorrenciasJson.Count == 0)
                {
                    foreach (var o in obras.Where(x => x.TemOcorrencia && !_sessao.ObrasConcluidasLocalmente.Contains(x.Id)))
                    {
                        obrasComOcorrenciaAberta.Add(o.Id);
                    }
                }

                TotalObras = obras.Count;
                TotalOcorrencias = obrasComOcorrenciaAberta.Count;
                ObrasConcluidas = obras.Count(o => !obrasComOcorrenciaAberta.Contains(o.Id) && EhObraConcluida(o));
                ObrasEmAndamento = obras.Count(o => !obrasComOcorrenciaAberta.Contains(o.Id) && !EhObraConcluida(o));

                ObrasRecentes.Clear();
                foreach (var o in obras.Take(5))
                {
                    string telefone = !string.IsNullOrWhiteSpace(o.Cliente?.Telefone) ? o.Cliente.Telefone : "Sem telefone";
                    string responsavel = !string.IsNullOrWhiteSpace(o.Montador?.Nome) ? o.Montador.Nome : $"Arq. #{o.ArquitetoId}";
                    bool temOcorrenciaReal = obrasComOcorrenciaAberta.Contains(o.Id);
                    bool concluida = EhObraConcluida(o);

                    string statusTexto = temOcorrenciaReal
                        ? "● Com Ocorrência"
                        : (concluida ? "● Concluída" : "● Em Andamento");

                    string corBorda = temOcorrenciaReal ? "#B91C1C" : (concluida ? "#1D4ED8" : "#15803D");
                    string corFundo = temOcorrenciaReal ? "#FEE2E2" : (concluida ? "#DBEAFE" : "#DCFCE7");
                    string corTexto = temOcorrenciaReal ? "#B91C1C" : (concluida ? "#1D4ED8" : "#15803D");

                    ObrasRecentes.Add(new ObraCardItem
                    {
                        Id = o.Id,
                        CodigoFormatado = $"LOTE #MED-{o.Codigo}",
                        TituloObra = o.NomeClienteExibicao,
                        TelefoneEArquiteto = $"{telefone} • {responsavel}",
                        Endereco = o.Cliente?.Endereco ?? "Endereço não informado",
                        StatusTexto = statusTexto,
                        CorBordaLateral = corBorda,
                        CorBadgeFundo = corFundo,
                        CorBadgeTexto = corTexto,
                        TextoBotaoAcao = _sessao.EhEscritorio ? "Ver Detalhes / Anexar PDF" : "Ver Detalhes / Iniciar PDF"
                    });
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", $"Não foi possível carregar o painel: {ex.Message}", "OK");
            }
            finally
            {
                Carregando = false;
            }
        }

        private async Task NovaObraClienteAsync()
        {
            if (!_sessao.EhEscritorio) return;
            await Shell.Current.GoToAsync(nameof(CadastrosPage));
        }

        private async Task VerTodasObrasAsync()
        {
            await Shell.Current.GoToAsync("//obras");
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

    public class ObraCardItem
    {
        public int Id { get; set; }
        public string CodigoFormatado { get; set; } = string.Empty;
        public string TituloObra { get; set; } = string.Empty;
        public string TelefoneEArquiteto { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string StatusTexto { get; set; } = string.Empty;
        public string CorBordaLateral { get; set; } = "#15803D";
        public string CorBadgeFundo { get; set; } = "#DCFCE7";
        public string CorBadgeTexto { get; set; } = "#15803D";
        public string TextoBotaoAcao { get; set; } = string.Empty;
    }
}