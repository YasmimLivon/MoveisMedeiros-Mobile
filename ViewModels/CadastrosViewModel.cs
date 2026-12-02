using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MoveisMedeirosMobile.Models;
using MoveisMedeirosMobile.Services;

namespace MoveisMedeirosMobile.ViewModels
{
    public class CadastrosViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _api;
        private readonly SessaoService _sessao;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<MontadorDto> Montadores { get; } = new();
        public ObservableCollection<ArquitetoDto> Arquitetos { get; } = new();

        public ObservableCollection<NovoItemObraForm> ItensObra { get; } = new()
        {
            new NovoItemObraForm { Numero = 1 }
        };

        public string ContagemItensTexto => ItensObra.Count == 1
            ? "1 item adicionado"
            : $"{ItensObra.Count} itens adicionados";

        private string _clienteNome = string.Empty;
        public string ClienteNome { get => _clienteNome; set { _clienteNome = value; OnPropertyChanged(); } }

        private string _clienteTelefone = string.Empty;
        public string ClienteTelefone { get => _clienteTelefone; set { _clienteTelefone = value; OnPropertyChanged(); } }

        private string _enderecoObra = string.Empty;
        public string EnderecoObra { get => _enderecoObra; set { _enderecoObra = value; OnPropertyChanged(); } }

        private DateTime _dataInspecao = DateTime.Today;
        public DateTime DataInspecao { get => _dataInspecao; set { _dataInspecao = value; OnPropertyChanged(); } }

        private DateTime _prazo = DateTime.Today.AddDays(15);
        public DateTime Prazo { get => _prazo; set { _prazo = value; OnPropertyChanged(); } }

        private ArquitetoDto? _arquitetoSelecionado;
        public ArquitetoDto? ArquitetoSelecionado
        {
            get => _arquitetoSelecionado;
            set { _arquitetoSelecionado = value; OnPropertyChanged(); }
        }

        private bool _novoMontador = false;
        public bool NovoMontador
        {
            get => _novoMontador;
            set
            {
                _novoMontador = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelecionarMontadorExistente));
            }
        }
        public bool SelecionarMontadorExistente => !NovoMontador;

        private MontadorDto? _montadorSelecionado;
        public MontadorDto? MontadorSelecionado
        {
            get => _montadorSelecionado;
            set
            {
                _montadorSelecionado = value;
                OnPropertyChanged();
                if (value != null && !NovoMontador)
                {
                    MontadorNome = value.Nome;
                    MontadorTelefone = value.Telefone;
                }
            }
        }

        private string _montadorNome = string.Empty;
        public string MontadorNome { get => _montadorNome; set { _montadorNome = value; OnPropertyChanged(); } }

        private string _montadorTelefone = string.Empty;
        public string MontadorTelefone { get => _montadorTelefone; set { _montadorTelefone = value; OnPropertyChanged(); } }

        private string _pdfCaminho = string.Empty;
        public string PdfCaminho
        {
            get => _pdfCaminho;
            set
            {
                _pdfCaminho = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TituloPdf));
                OnPropertyChanged(nameof(SubtituloPdf));
            }
        }

        public string TituloPdf => string.IsNullOrWhiteSpace(PdfCaminho)
            ? "Anexar PDF de Planejamento da Obra"
            : $"PDF Selecionado: {Path.GetFileName(PdfCaminho)}";

        public string SubtituloPdf => string.IsNullOrWhiteSpace(PdfCaminho)
            ? "Toque para selecionar o arquivo PDF do celular"
            : "Toque novamente para alterar o arquivo";

        private bool _carregando;
        public bool Carregando { get => _carregando; set { _carregando = value; OnPropertyChanged(); } }

        public ICommand VoltarCommand { get; }
        public ICommand AlternarModoMontadorCommand { get; }
        public ICommand SelecionarPdfCommand { get; }
        public ICommand AdicionarOutroItemCommand { get; }
        public ICommand RemoverItemCommand { get; }
        public ICommand SalvarObraCommand { get; }

        public CadastrosViewModel(ApiService api, SessaoService sessao)
        {
            _api = api;
            _sessao = sessao;

            VoltarCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
            AlternarModoMontadorCommand = new Command(() =>
            {
                NovoMontador = !NovoMontador;
                if (NovoMontador)
                {
                    MontadorNome = string.Empty;
                    MontadorTelefone = string.Empty;
                }
                else if (MontadorSelecionado != null)
                {
                    MontadorNome = MontadorSelecionado.Nome;
                    MontadorTelefone = MontadorSelecionado.Telefone;
                }
            });
            SelecionarPdfCommand = new Command(async () => await SelecionarPdfAsync());
            AdicionarOutroItemCommand = new Command(AdicionarOutroItem);
            RemoverItemCommand = new Command<NovoItemObraForm>(RemoverItem);
            SalvarObraCommand = new Command(async () => await SalvarObraAsync());
        }

        private void AdicionarOutroItem()
        {
            ItensObra.Add(new NovoItemObraForm { Numero = ItensObra.Count + 1 });
            OnPropertyChanged(nameof(ContagemItensTexto));
        }

        private void RemoverItem(NovoItemObraForm item)
        {
            if (item == null || ItensObra.Count <= 1) return;
            ItensObra.Remove(item);

            for (int i = 0; i < ItensObra.Count; i++)
                ItensObra[i].Numero = i + 1;

            OnPropertyChanged(nameof(ContagemItensTexto));
        }

        public async Task CarregarListasAsync()
        {
            if (Carregando) return;
            Carregando = true;

            try
            {
                var montadores = await _api.ObterMontadoresAsync();
                var arquitetos = await _api.ObterArquitetosAsync();

                Montadores.Clear();
                foreach (var m in montadores) Montadores.Add(m);

                Arquitetos.Clear();
                foreach (var a in arquitetos) Arquitetos.Add(a);

                if (Montadores.Count > 0)
                    MontadorSelecionado = Montadores[0];
                else
                    NovoMontador = true;

                if (Arquitetos.Count > 0)
                    ArquitetoSelecionado = Arquitetos[0];
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", $"Falha ao carregar equipas: {ex.Message}", "OK");
            }
            finally
            {
                Carregando = false;
            }
        }

        private async Task SelecionarPdfAsync()
        {
            try
            {
                var arquivo = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Selecione o PDF de Planejamento da Obra",
                    FileTypes = FilePickerFileType.Pdf
                });

                if (arquivo != null)
                    PdfCaminho = arquivo.FullPath;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("PDF", $"Não foi possível selecionar o ficheiro: {ex.Message}", "OK");
            }
        }

        private async Task SalvarObraAsync()
        {
            if (Carregando) return;

            if (string.IsNullOrWhiteSpace(ClienteNome) || string.IsNullOrWhiteSpace(ClienteTelefone))
            {
                await Shell.Current.DisplayAlertAsync("Atenção", "Preencha o Nome e o Telefone/WhatsApp do Cliente.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EnderecoObra))
            {
                await Shell.Current.DisplayAlertAsync("Atenção", "Preencha o Endereço Completo do Local da obra.", "OK");
                return;
            }

            Carregando = true;
            try
            {
                bool clienteOk = await _api.CriarClienteAsync(new CriarClienteDto
                {
                    Nome = ClienteNome.Trim(),
                    Telefone = ClienteTelefone.Trim(),
                    Endereco = EnderecoObra.Trim()
                });

                if (!clienteOk)
                {
                    await Shell.Current.DisplayAlertAsync("Erro ao Criar Cliente", _api.UltimoErro, "OK");
                    return;
                }

                var clientes = await _api.ObterClientesAsync();
                var clienteCriado = clientes.LastOrDefault(c => c.Nome.Equals(ClienteNome.Trim(), StringComparison.OrdinalIgnoreCase))
                                    ?? clientes.LastOrDefault();

                if (clienteCriado == null)
                {
                    await Shell.Current.DisplayAlertAsync("Erro", "Não foi possível obter o ID do cliente criado.", "OK");
                    return;
                }

                int montadorIdFinal;
                if (NovoMontador || MontadorSelecionado == null)
                {
                    if (string.IsNullOrWhiteSpace(MontadorNome))
                    {
                        await Shell.Current.DisplayAlertAsync("Atenção", "Informe o Nome do Montador.", "OK");
                        return;
                    }

                    bool montadorOk = await _api.CriarMontadorAsync(new CriarMontadorDto
                    {
                        Nome = MontadorNome.Trim(),
                        Telefone = MontadorTelefone.Trim()
                    });

                    if (!montadorOk)
                    {
                        await Shell.Current.DisplayAlertAsync("Erro ao Criar Montador", _api.UltimoErro, "OK");
                        return;
                    }

                    var montadoresAtualizados = await _api.ObterMontadoresAsync();
                    var montadorCriado = montadoresAtualizados.LastOrDefault();
                    if (montadorCriado == null)
                    {
                        await Shell.Current.DisplayAlertAsync("Erro", "Não foi possível obter o ID do montador.", "OK");
                        return;
                    }
                    montadorIdFinal = montadorCriado.Id;
                }
                else
                {
                    montadorIdFinal = MontadorSelecionado.Id;
                }

                int arquitetoIdFinal = ArquitetoSelecionado?.Id ?? 1;
                int codigoGerado = new Random().Next(100, 999);

                bool obraOk = await _api.CriarObraAsync(new CriarObraDto
                {
                    Codigo = codigoGerado,
                    ClienteId = clienteCriado.Id,
                    MontadorId = montadorIdFinal,
                    ArquitetoId = arquitetoIdFinal,
                    DataInspecao = DateOnly.FromDateTime(DataInspecao),
                    Prazo = DateOnly.FromDateTime(Prazo),
                    PDF = PdfCaminho,
                    Status = "Em Andamento"
                });

                if (!obraOk)
                {
                    await Shell.Current.DisplayAlertAsync("Erro ao Salvar Obra", _api.UltimoErro, "OK");
                    return;
                }

                var obrasAtualizadas = await _api.ObterObrasAsync();
                var obraCriada = obrasAtualizadas.LastOrDefault(o => o.Codigo == codigoGerado && o.ClienteId == clienteCriado.Id)
                                 ?? obrasAtualizadas.LastOrDefault();

                if (obraCriada != null)
                {
                    var itensValidos = ItensObra
                        .Where(i => !string.IsNullOrWhiteSpace(i.NomeItem) || !string.IsNullOrWhiteSpace(i.Ambiente))
                        .ToList();

                    if (itensValidos.Count == 0)
                    {
                        await _api.CriarItemObraAsync(new
                        {
                            obraId = obraCriada.Id,
                            nomeItem = "Montagem Geral",
                            local = "Ambiente Principal",
                            cor = "",
                            medidas = ""
                        });
                    }
                    else
                    {
                        foreach (var item in itensValidos)
                        {
                            await _api.CriarItemObraAsync(new
                            {
                                obraId = obraCriada.Id,
                                nomeItem = string.IsNullOrWhiteSpace(item.NomeItem) ? "Móvel Planejado" : item.NomeItem.Trim(),
                                local = item.Ambiente.Trim(),
                                cor = item.CorAcabamento.Trim(),
                                medidas = item.Medidas.Trim()
                            });
                        }
                    }
                }

                await Shell.Current.DisplayAlertAsync("Sucesso", $"Obra #MED-{codigoGerado} guardada com sucesso!", "OK");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", $"Falha ao guardar obra: {ex.Message}", "OK");
            }
            finally
            {
                Carregando = false;
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class NovoItemObraForm : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private int _numero = 1;
        public int Numero
        {
            get => _numero;
            set
            {
                _numero = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Numero)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TituloItem)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PodeRemover)));
            }
        }

        public string TituloItem => $"Item {Numero}";

        public string NomeItem { get; set; } = string.Empty;
        public string Ambiente { get; set; } = string.Empty;
        public string CorAcabamento { get; set; } = string.Empty;
        public string Medidas { get; set; } = string.Empty;
        public bool PodeRemover => Numero > 1;
    }
}