using SALUDABLE_IOS.Models;
using SALUDABLE_IOS.Services;
using SALUDABLE_IOS.Views;
using System.Windows.Input;

namespace SALUDABLE_IOS.ViewModels
{
    public class RecetasViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;

        private List<Receta> _recetas;
        public List<Receta> Recetas
        {
            get => _recetas;
            set => SetProperty(ref _recetas, value);
        }

        private List<Receta> _recetasFiltradas;
        public List<Receta> RecetasFiltradas
        {
            get => _recetasFiltradas;
            set => SetProperty(ref _recetasFiltradas, value);
        }

        private string _textoBusqueda;
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                SetProperty(ref _textoBusqueda, value);
               
            }
        }

        private bool _estaCargando;
        public bool EstaCargando
        {
            get => _estaCargando;
            set => SetProperty(ref _estaCargando, value);
        }

        public ICommand CargarRecetasCommand { get; }
        public ICommand VerDetalleCommand { get; }
        public ICommand FiltrarPorIngredienteCommand { get; }
        public ICommand CerrarSesionCommand { get; }

        public RecetasViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            CargarRecetasCommand = new Command(async () => await CargarRecetasAsync());
            VerDetalleCommand = new Command<Receta>(async (receta) => await VerDetalleAsync(receta));
            FiltrarPorIngredienteCommand = new Command<string>(async (ingrediente) => await FiltrarPorIngredienteAsync(ingrediente));
            CerrarSesionCommand = new Command(async () => await CerrarSesionAsync());

            // Cargar recetas al iniciar
            CargarRecetasCommand.Execute(null);
        }

        private async Task CargarRecetasAsync()
        {
            EstaCargando = true;

            try
            {
                Recetas = await _databaseService.ObtenerTodasRecetasAsync();
                RecetasFiltradas = Recetas;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"Error al cargar recetas: {ex.Message}", "OK");
            }
            finally
            {
                EstaCargando = false;
            }
        }

       

        private async Task FiltrarPorIngredienteAsync(string ingrediente)
        {
            if (string.IsNullOrWhiteSpace(ingrediente))
                return;

            EstaCargando = true;

            try
            {
                RecetasFiltradas = await _databaseService.BuscarRecetasPorIngredienteAsync(ingrediente);
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"Error al filtrar: {ex.Message}", "OK");
            }
            finally
            {
                EstaCargando = false;
            }
        }

        private async Task VerDetalleAsync(Receta receta)
        {
            if (receta == null)
                return;

            // Pasar el ID de la receta como parámetro
            await Shell.Current.GoToAsync($"{nameof(DetalleRecetaPage)}?id={receta.Id}");
        }

        private async Task CerrarSesionAsync()
        {
            bool confirmar = await Application.Current.MainPage.DisplayAlert(
                "Cerrar Sesión",
                "¿Estás seguro de salir?",
                "Sí", "No");

            if (confirmar)
            {
                Preferences.Remove("UsuarioNombre");
                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
            }
        }
    }
}