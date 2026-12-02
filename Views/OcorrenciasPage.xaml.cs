using MoveisMedeirosMobile.ViewModels;

namespace MoveisMedeirosMobile.Views;

[QueryProperty(nameof(ObraId), "obraId")]
public partial class OcorrenciasPage : ContentPage
{
    private readonly OcorrenciasViewModel _viewModel;

    public int ObraId
    {
        set
        {
            if (_viewModel != null)
                _viewModel.ObraIdFiltro = value;
        }
    }

    public OcorrenciasPage(OcorrenciasViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CarregarDadosAsync();
    }
}