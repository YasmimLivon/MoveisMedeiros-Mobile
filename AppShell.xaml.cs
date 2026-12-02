using MoveisMedeirosMobile.Services;
using MoveisMedeirosMobile.Views;

namespace MoveisMedeirosMobile;

public partial class AppShell : Shell
{
    private readonly SessaoService _sessao;

    public AppShell(SessaoService sessao)
    {
        InitializeComponent();
        _sessao = sessao;

        Routing.RegisterRoute(nameof(CadastrosPage), typeof(CadastrosPage));
        Routing.RegisterRoute(nameof(ItensObraPage), typeof(ItensObraPage));
        Routing.RegisterRoute(nameof(RelatarOcorrenciaPage), typeof(RelatarOcorrenciaPage));
        Routing.RegisterRoute(nameof(OcorrenciasPage), typeof(OcorrenciasPage));
    }

    protected override void OnNavigating(ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);

        var destino = args.Target.Location.OriginalString;

        if (destino.Contains(nameof(CadastrosPage)) && !_sessao.EhEscritorio)
        {
            args.Cancel();
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await DisplayAlert("Acesso Negado", "Apenas usuários do Escritório podem cadastrar clientes e obras.", "OK");
            });
        }
    }
}