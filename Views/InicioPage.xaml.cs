using MoveisMedeirosMobile.ViewModels;

namespace MoveisMedeirosMobile.Views;

public partial class InicioPage : ContentPage
{
    public InicioPage(InicioViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is InicioViewModel vm)
            await vm.CarregarDadosAsync();
    }
}