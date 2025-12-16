using Microsoft.Maui.Controls;
using SALUDABLE_IOS.Views;
using System.Windows.Input;

namespace SALUDABLE_IOS.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _nombre;
        public string Nombre
        {
            get => _nombre;
            set => SetProperty(ref _nombre, value);
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new Command(ExecuteLogin);
        }

        private async void ExecuteLogin()
        {
            if (string.IsNullOrWhiteSpace(Nombre))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Ingresa tu nombre", "OK");
                return;
            }

            // Guardar nombre en preferencias
            Preferences.Set("UsuarioNombre", Nombre);

            // Navegar a la página de recetas
            await Shell.Current.GoToAsync($"//{nameof(RecetasPage)}");
        }
    }
}