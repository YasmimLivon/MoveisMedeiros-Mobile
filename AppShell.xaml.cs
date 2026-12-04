using MoveisMedeirosMobile.Services;
using MoveisMedeirosMobile.Views;

namespace MoveisMedeirosMobile;

public partial class AppShell : Shell
{
    private readonly SessaoService _sessao;
    private static bool _rotasRegistradas;

    public AppShell(SessaoService sessao)
    {
        InitializeComponent();
        _sessao = sessao;

        if (!_rotasRegistradas)
        {
            Routing.RegisterRoute(nameof(CadastrosPage), typeof(CadastrosPage));
            Routing.RegisterRoute(nameof(ItensObraPage), typeof(ItensObraPage));
            Routing.RegisterRoute(nameof(RelatarOcorrenciaPage), typeof(RelatarOcorrenciaPage));
            Routing.RegisterRoute(nameof(OcorrenciasPage), typeof(OcorrenciasPage));
            _rotasRegistradas = true;
        }

        AtualizarAbasPorPerfil();
    }

    public void AtualizarAbasPorPerfil()
    {
        if (MainTabBar == null || TabOcorrencias == null)
            return;

        if (_sessao.EhEscritorio)
        {
            if (MainTabBar.Items.Contains(TabOcorrencias))
                MainTabBar.Items.Remove(TabOcorrencias);
        }
        else
        {
            if (!MainTabBar.Items.Contains(TabOcorrencias))
                MainTabBar.Items.Add(TabOcorrencias);
        }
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
                await DisplayAlertAsync("Acesso Negado", "Apenas usuários do Escritório podem cadastrar clientes e obras.", "OK");
            });
            return;
        }

        if (destino.Contains("inicio") || destino.Contains("obras") || destino.Contains("main"))
        {
            AtualizarAbasPorPerfil();
        }
    }
}