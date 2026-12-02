using MoveisMedeirosMobile.ViewModels;

namespace MoveisMedeirosMobile.Views;

[QueryProperty(nameof(ObraId), "obraId")]
public partial class ItensObraPage : ContentPage
{
    private readonly ItensObraViewModel _viewModel;
    private int _obraId;

    public int ObraId
    {
        get => _obraId;
        set
        {
            _obraId = value;
            _ = _viewModel.CarregarDadosAsync(_obraId);
        }
    }

    public ItensObraPage(ItensObraViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
}