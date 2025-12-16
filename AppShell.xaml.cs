using Microsoft.Maui.Controls;

namespace SALUDABLE_IOS
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Registrar todas las rutas
            Routing.RegisterRoute(nameof(Views.LoginPage), typeof(Views.LoginPage));
            Routing.RegisterRoute(nameof(Views.RecetasPage), typeof(Views.RecetasPage));
            Routing.RegisterRoute(nameof(Views.DetalleRecetaPage), typeof(Views.DetalleRecetaPage));
        }
    }
}