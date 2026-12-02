using MoveisMedeirosMobile.ViewModels;

namespace MoveisMedeirosMobile.Views;

[QueryProperty(nameof(ObraId), "obraId")]
public partial class RelatarOcorrenciaPage : ContentPage
{
    private readonly RelatarOcorrenciaViewModel _viewModel;
    private int _obraId;

    public int ObraId
    {
        get => _obraId;
        set
        {
            _obraId = value;
            if (_viewModel != null)
            {
                _ = _viewModel.CarregarObraAsync(_obraId);
            }
        }
    }

    public RelatarOcorrenciaPage(RelatarOcorrenciaViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
}