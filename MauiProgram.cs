using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using SALUDABLE_IOS.Services;

namespace SALUDABLE_IOS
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

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Registrar servicios
            builder.Services.AddSingleton<RecetaService>();

            // Registrar Views
            builder.Services.AddTransient<Views.LoginPage>();
            builder.Services.AddTransient<Views.RecetasPage>();
            builder.Services.AddTransient<Views.DetalleRecetaPage>();

            return builder.Build();
        }
    }
}