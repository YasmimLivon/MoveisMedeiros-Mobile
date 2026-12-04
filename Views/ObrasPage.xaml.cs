using MoveisMedeirosMobile.ViewModels;

namespace MoveisMedeirosMobile.Views;

public partial class ObrasPage : ContentPage
{
    public ObrasPage(ObrasViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ObrasViewModel vm)
        {
            MainThread.BeginInvokeOnMainThread(async () => await vm.CarregarObrasAsync());
        }
    }
}