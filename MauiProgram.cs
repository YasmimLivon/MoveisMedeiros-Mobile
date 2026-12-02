using Microsoft.Extensions.Logging;
using MoveisMedeirosMobile.Services;
using MoveisMedeirosMobile.ViewModels;
using MoveisMedeirosMobile.Views;

namespace MoveisMedeirosMobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<SessaoService>();
            builder.Services.AddSingleton<ApiService>();
            builder.Services.AddSingleton<AppShell>();

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPage>();

            builder.Services.AddTransient<InicioViewModel>();
            builder.Services.AddTransient<InicioPage>();

            builder.Services.AddTransient<ObrasViewModel>();
            builder.Services.AddTransient<ObrasPage>();

            builder.Services.AddTransient<CadastrosViewModel>();
            builder.Services.AddTransient<CadastrosPage>();

            builder.Services.AddTransient<ItensObraViewModel>();
            builder.Services.AddTransient<ItensObraPage>();

            builder.Services.AddTransient<RelatarOcorrenciaPage>();
            builder.Services.AddTransient<RelatarOcorrenciaViewModel>();

            builder.Services.AddTransient<OcorrenciasPage>();
            builder.Services.AddTransient<OcorrenciasViewModel>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("SemSublinhado", (handler, view) =>
            {
#if ANDROID
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
            });

            Microsoft.Maui.Handlers.DatePickerHandler.Mapper.AppendToMapping("SemSublinhado", (handler, view) =>
            {
#if ANDROID
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
            });

            return builder.Build();
        }
    }
}