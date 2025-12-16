using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace SALUDABLE_IOS.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnIngresarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NombreEntry.Text))
            {
                await DisplayAlert("Error", "Ingresa tu nombre", "OK");
                return;
            }

            // Guardar el nombre en Preferences
            Preferences.Set("UsuarioNombre", NombreEntry.Text);

            // Navegar a la página de recetas
            await Shell.Current.GoToAsync("//RecetasPage");
        }
    }
}