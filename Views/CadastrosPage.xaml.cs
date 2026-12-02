using MoveisMedeirosMobile.ViewModels;

namespace MoveisMedeirosMobile.Views;

public partial class CadastrosPage : ContentPage
{
    private readonly CadastrosViewModel _viewModel;

    public CadastrosPage(CadastrosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CarregarListasAsync();
    }
}