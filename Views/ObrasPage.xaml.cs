using MoveisMedeirosMobile.ViewModels;

namespace MoveisMedeirosMobile.Views;

public partial class ObrasPage : ContentPage
{
    private readonly ObrasViewModel _viewModel;

    public ObrasPage(ObrasViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CarregarObrasAsync();
    }
}