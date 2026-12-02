using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;
using MoveisMedeirosMobile.Models;
using MoveisMedeirosMobile.Services;

namespace MoveisMedeirosMobile.ViewModels
{
    public class ItensObraViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _api;
        private readonly SessaoService _sessao;

        public event PropertyChangedEventHandler? PropertyChanged;

        private int _obraId;
        public int ObraId
        {
            get => _obraId;
            set { _obraId = value; OnPropertyChanged(); }
        }

        private int _itemObraId;
        private int? _checklistIdExistente;

        private string _tituloObra = "Carregando...";
        public string TituloObra { get => _tituloObra; set { _tituloObra = value; OnPropertyChanged(); } }

        private string _statusTexto = "● Em Andamento";
        public string StatusTexto
        {
            get => _statusTexto;
            set
            {
                _statusTexto = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TemOcorrencia));
            }
        }

        public bool TemOcorrencia => StatusTexto?.Contains("Com Ocorrência", StringComparison.OrdinalIgnoreCase) == true;

        private string _corBordaLateral = "#15803D";
        public string CorBordaLateral { get => _corBordaLateral; set { _corBordaLateral = value; OnPropertyChanged(); } }

        private string _corBadgeFundo = "#DCFCE7";
        public string CorBadgeFundo { get => _corBadgeFundo; set { _corBadgeFundo = value; OnPropertyChanged(); } }

        private string _corBadgeTexto = "#15803D";
        public string CorBadgeTexto { get => _corBadgeTexto; set { _corBadgeTexto = value; OnPropertyChanged(); } }

        private string _clienteNome = "-";
        public string ClienteNome { get => _clienteNome; set { _clienteNome = value; OnPropertyChanged(); } }

        private string _montadorNome = "-";
        public string MontadorNome { get => _montadorNome; set { _montadorNome = value; OnPropertyChanged(); } }

        private string _telefone = "-";
        public string Telefone { get => _telefone; set { _telefone = value; OnPropertyChanged(); } }

        private string _endereco = "-";
        public string Endereco { get => _endereco; set { _endereco = value; OnPropertyChanged(); } }

        private string _etapaTexto = "Etapa 1 de 4";
        public string EtapaTexto { get => _etapaTexto; set { _etapaTexto = value; OnPropertyChanged(); } }

        private string? _pdfUrl;

        public ObservableCollection<ItemObraResumo> ItensDaObra { get; } = new();

        private ItemObraResumo? _itemSelecionado;
        public ItemObraResumo? ItemSelecionado
        {
            get => _itemSelecionado;
            set
            {
                _itemSelecionado = value;
                OnPropertyChanged();
                if (value != null)
                {
                    _itemObraId = value.Id;
                    CarregarDadosDoItem(value);
                }
            }
        }

        public bool TemMultiplosItens => ItensDaObra.Count > 1;

        private bool _chapa;
        public bool Chapa
        {
            get => _chapa;
            set { _chapa = value; OnPropertyChanged(); AtualizarProgressoChecklist(); }
        }

        private bool _cor;
        public bool Cor
        {
            get => _cor;
            set { _cor = value; OnPropertyChanged(); AtualizarProgressoChecklist(); }
        }

        private bool _cantosBordas;
        public bool CantosBordas
        {
            get => _cantosBordas;
            set { _cantosBordas = value; OnPropertyChanged(); AtualizarProgressoChecklist(); }
        }

        private bool _fitas;
        public bool Fitas
        {
            get => _fitas;
            set { _fitas = value; OnPropertyChanged(); AtualizarProgressoChecklist(); }
        }

        private bool _emendas;
        public bool Emendas
        {
            get => _emendas;
            set { _emendas = value; OnPropertyChanged(); AtualizarProgressoChecklist(); }
        }

        private string _descricaoAcao = string.Empty;
        public string DescricaoAcao
        {
            get => _descricaoAcao;
            set { _descricaoAcao = value; OnPropertyChanged(); }
        }

        private string _resumoProgresso = "0 de 5 concluídos";
        public string ResumoProgresso { get => _resumoProgresso; set { _resumoProgresso = value; OnPropertyChanged(); } }

        private double _progressoValor;
        public double ProgressoValor { get => _progressoValor; set { _progressoValor = value; OnPropertyChanged(); } }

        public ObservableCollection<FotoItem> FotosAnexadas { get; } = new();
        public string ContagemFotosTexto => $"{FotosAnexadas.Count} anexadas";

        private bool _carregando;
        public bool Carregando { get => _carregando; set { _carregando = value; OnPropertyChanged(); } }

        public ICommand VoltarCommand { get; }
        public ICommand SairCommand { get; }
        public ICommand VisualizarPdfCommand { get; }
        public ICommand AlternarCheckCommand { get; }
        public ICommand AdicionarFotoCommand { get; }
        public ICommand RemoverFotoCommand { get; }
        public ICommand RelatarOcorrenciaCommand { get; }
        public ICommand SolucionarOcorrenciaCommand { get; }
        public ICommand EditarObraCommand { get; }
        public ICommand EnviarChecklistCommand { get; }

        public ItensObraViewModel(ApiService api, SessaoService sessao)
        {
            _api = api;
            _sessao = sessao;

            VoltarCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
            SairCommand = new Command(async () => await SairAsync());
            VisualizarPdfCommand = new Command(async () => await VisualizarPdfAsync());
            AlternarCheckCommand = new Command<string>(AlternarCheck);
            AdicionarFotoCommand = new Command(async () => await AdicionarFotoAsync());
            RemoverFotoCommand = new Command<FotoItem>(RemoverFoto);
            RelatarOcorrenciaCommand = new Command(async () => await RelatarOcorrenciaAsync());
            SolucionarOcorrenciaCommand = new Command(async () => await SolucionarOcorrenciaAsync());
            EditarObraCommand = new Command(async () => await EditarObraAsync());
            EnviarChecklistCommand = new Command(async () => await EnviarChecklistAsync());
        }

        public async Task CarregarDadosAsync(int obraId)
        {
            if (Carregando || obraId <= 0) return;
            ObraId = obraId;
            Carregando = true;

            try
            {
                var obra = await _api.ObterObraPorIdAsync(obraId);
                if (obra != null)
                {
                    TituloObra = obra.NomeClienteExibicao;
                    ClienteNome = obra.Cliente?.Nome ?? $"Cliente #{obra.ClienteId}";
                    MontadorNome = obra.Montador?.Nome ?? $"Montador #{obra.MontadorId}";
                    Telefone = !string.IsNullOrWhiteSpace(obra.Cliente?.Telefone) ? obra.Cliente.Telefone : "Sem telefone";
                    Endereco = !string.IsNullOrWhiteSpace(obra.Cliente?.Endereco) ? obra.Cliente.Endereco : "Endereço não informado";
                    _pdfUrl = obra.Pdf;

                    StatusTexto = obra.TemOcorrencia ? "● Com Ocorrência" : $"● {obra.Status}";
                    CorBordaLateral = obra.TemOcorrencia ? "#B91C1C" : "#15803D";
                    CorBadgeFundo = obra.TemOcorrencia ? "#FEE2E2" : "#DCFCE7";
                    CorBadgeTexto = obra.TemOcorrencia ? "#B91C1C" : "#15803D";
                }

                var detalhesJson = await _api.ObterDetalhesItensPorObraAsync(obraId);
                ItensDaObra.Clear();

                if (detalhesJson.HasValue && detalhesJson.Value.ValueKind == JsonValueKind.Array)
                {
                    foreach (var el in detalhesJson.Value.EnumerateArray())
                    {
                        var item = new ItemObraResumo
                        {
                            Id = el.TryGetProperty("id", out var idProp) ? idProp.GetInt32() : 0,
                            NomeItem = el.TryGetProperty("nomeItem", out var nomeProp) ? (nomeProp.GetString() ?? "Ambiente") : "Ambiente",
                            Local = el.TryGetProperty("local", out var localProp) ? (localProp.GetString() ?? "") : "",
                            RawJson = el.Clone()
                        };
                        ItensDaObra.Add(item);
                    }
                }

                OnPropertyChanged(nameof(TemMultiplosItens));

                if (ItensDaObra.Count > 0)
                {
                    ItemSelecionado = ItensDaObra[0];
                    EtapaTexto = $"Etapa 1 de {ItensDaObra.Count}";
                }
                else
                {
                    AtualizarProgressoChecklist();
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", $"Falha ao carregar detalhes da obra: {ex.Message}", "OK");
            }
            finally
            {
                Carregando = false;
            }
        }

        private void CarregarDadosDoItem(ItemObraResumo item)
        {
            _checklistIdExistente = null;
            Chapa = false;
            Cor = false;
            CantosBordas = false;
            Fitas = false;
            Emendas = false;
            DescricaoAcao = string.Empty;
            FotosAnexadas.Clear();

            if (item.RawJson.ValueKind == JsonValueKind.Object)
            {
                JsonElement chk = default;
                bool achou = false;

                if (item.RawJson.TryGetProperty("checklist", out var chkObj) && chkObj.ValueKind == JsonValueKind.Object)
                {
                    chk = chkObj;
                    achou = true;
                }
                else if (item.RawJson.TryGetProperty("checklists", out var chkArr) && chkArr.ValueKind == JsonValueKind.Array && chkArr.GetArrayLength() > 0)
                {
                    chk = chkArr[chkArr.GetArrayLength() - 1];
                    achou = true;
                }

                if (achou)
                {
                    if (chk.TryGetProperty("id", out var cid)) _checklistIdExistente = cid.GetInt32();
                    if (chk.TryGetProperty("chapa", out var c1)) Chapa = c1.GetBoolean();
                    if (chk.TryGetProperty("cor", out var c2)) Cor = c2.GetBoolean();
                    if (chk.TryGetProperty("cantosBordas", out var c3)) CantosBordas = c3.GetBoolean();
                    if (chk.TryGetProperty("fitas", out var c4)) Fitas = c4.GetBoolean();
                    if (chk.TryGetProperty("emendas", out var c5)) Emendas = c5.GetBoolean();
                    if (chk.TryGetProperty("descricao", out var desc)) DescricaoAcao = desc.GetString() ?? string.Empty;
                }
            }

            int idx = ItensDaObra.IndexOf(item) + 1;
            EtapaTexto = $"Etapa {idx} de {Math.Max(1, ItensDaObra.Count)}";
            OnPropertyChanged(nameof(ContagemFotosTexto));
            AtualizarProgressoChecklist();
        }

        private void AlternarCheck(string campo)
        {
            switch (campo)
            {
                case "Chapa": Chapa = !Chapa; break;
                case "Cor": Cor = !Cor; break;
                case "CantosBordas": CantosBordas = !CantosBordas; break;
                case "Fitas": Fitas = !Fitas; break;
                case "Emendas": Emendas = !Emendas; break;
            }
        }

        private void AtualizarProgressoChecklist()
        {
            int concluidos = 0;
            if (Chapa) concluidos++;
            if (Cor) concluidos++;
            if (CantosBordas) concluidos++;
            if (Fitas) concluidos++;
            if (Emendas) concluidos++;

            ResumoProgresso = $"{concluidos} de 5 concluídos";
            ProgressoValor = concluidos / 5.0;
        }

        private async Task VisualizarPdfAsync()
        {
            if (string.IsNullOrWhiteSpace(_pdfUrl))
            {
                await Shell.Current.DisplayAlertAsync("PDF do Planejamento", "Nenhum arquivo PDF foi anexado a esta obra ainda.", "OK");
                return;
            }

            try
            {
                if (Uri.TryCreate(_pdfUrl, UriKind.Absolute, out var uri))
                {
                    await Launcher.Default.OpenAsync(uri);
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("PDF Anexado", $"Arquivo: {_pdfUrl}", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", $"Não foi possível abrir o PDF: {ex.Message}", "OK");
            }
        }

        private async Task AdicionarFotoAsync()
        {
            string escolha = await Shell.Current.DisplayActionSheetAsync("Registro Fotográfico", "Cancelar", null, "Tirar Foto com Câmera", "Escolher da Galeria");

            FileResult? foto = null;
            try
            {
                if (escolha == "Tirar Foto com Câmera" && MediaPicker.Default.IsCaptureSupported)
                    foto = await MediaPicker.Default.CapturePhotoAsync();
                else if (escolha == "Escolher da Galeria")
                    foto = await MediaPicker.Default.PickPhotoAsync();

                if (foto == null) return;

                using var stream = await foto.OpenReadAsync();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                string base64 = Convert.ToBase64String(ms.ToArray());

                FotosAnexadas.Add(new FotoItem
                {
                    CaminhoLocal = foto.FullPath,
                    Base64 = $"data:image/jpeg;base64,{base64}",
                    HoraFormatada = DateTime.Now.ToString("HH:mm")
                });
                OnPropertyChanged(nameof(ContagemFotosTexto));
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Câmera/Galeria", $"Não foi possível anexar a foto: {ex.Message}", "OK");
            }
        }

        private void RemoverFoto(FotoItem foto)
        {
            if (foto == null) return;
            FotosAnexadas.Remove(foto);
            OnPropertyChanged(nameof(ContagemFotosTexto));
        }

        private async Task RelatarOcorrenciaAsync()
        {
            await Shell.Current.GoToAsync($"{nameof(Views.RelatarOcorrenciaPage)}?obraId={ObraId}");
        }

        private async Task SolucionarOcorrenciaAsync()
        {
            await Shell.Current.GoToAsync($"{nameof(Views.OcorrenciasPage)}?obraId={ObraId}");
        }

        private async Task EditarObraAsync()
        {
            if (_sessao.EhEscritorio)
            {
                bool concluir = await Shell.Current.DisplayAlertAsync("Ações da Obra", "Deseja marcar esta obra como Concluída?", "Concluir Obra", "Cancelar");
                if (concluir)
                {
                    bool ok = await _api.ConcluirObraAsync(ObraId);
                    if (ok)
                    {
                        await Shell.Current.DisplayAlertAsync("Sucesso", "Obra marcada como concluída!", "OK");
                        await CarregarDadosAsync(ObraId);
                    }
                }
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Edição", "Marque os itens do checklist acima, preencha a descrição e clique em Enviar.", "OK");
            }
        }

        private async Task EnviarChecklistAsync()
        {
            if (string.IsNullOrWhiteSpace(DescricaoAcao))
            {
                await Shell.Current.DisplayAlertAsync("Campo Obrigatório", "Por favor, descreva a ação realizada no canteiro antes de enviar.", "OK");
                return;
            }

            if (_itemObraId <= 0)
            {
                await Shell.Current.DisplayAlertAsync("Atenção", "Esta obra ainda não possui itens/ambientes cadastrados para vincular o checklist.", "OK");
                return;
            }

            Carregando = true;
            try
            {
                bool tudoConcluido = Chapa && Cor && CantosBordas && Fitas && Emendas;

                var dto = new CriarCheckboxDto
                {
                    ItensObraId = _itemObraId,
                    MontadorId = _sessao.MontadorId ?? _sessao.UsuarioId,
                    Chapa = Chapa,
                    Cor = Cor,
                    CantosBordas = CantosBordas,
                    Fitas = Fitas,
                    Emendas = Emendas,
                    Medidas = true,
                    Descricao = DescricaoAcao.Trim(),
                    Status = tudoConcluido,
                    Fotos = FotosAnexadas.Select(f => f.Base64).ToList()
                };

                bool sucesso = _checklistIdExistente.HasValue
                    ? await _api.AtualizarChecklistAsync(_checklistIdExistente.Value, dto)
                    : await _api.CriarChecklistAsync(dto);

                if (sucesso)
                {
                    await Shell.Current.DisplayAlertAsync("Sucesso", "Progresso e checklist salvos com sucesso!", "OK");
                    await CarregarDadosAsync(ObraId);
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Erro ao Enviar", _api.UltimoErro, "OK");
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

    public class ItemObraResumo
    {
        public int Id { get; set; }
        public string NomeItem { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;
        public JsonElement RawJson { get; set; }
        public string Exibicao => string.IsNullOrWhiteSpace(Local) ? NomeItem : $"{NomeItem} ({Local})";
    }

    public class FotoItem
    {
        public string CaminhoLocal { get; set; } = string.Empty;
        public string Base64 { get; set; } = string.Empty;
        public string HoraFormatada { get; set; } = string.Empty;
    }
}