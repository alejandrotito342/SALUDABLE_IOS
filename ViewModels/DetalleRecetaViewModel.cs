using System.Windows.Input;
using SALUDABLE_IOS.Models;
using SALUDABLE_IOS.Services;

namespace SALUDABLE_IOS.ViewModels
{
    public class DetalleRecetaViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;

        private Receta _receta;
        public Receta Receta
        {
            get => _receta;
            set => SetProperty(ref _receta, value);
        }

        private List<string> _ingredientes;
        public List<string> Ingredientes
        {
            get => _ingredientes;
            set => SetProperty(ref _ingredientes, value);
        }

        private List<string> _enfermedadesCompatibles;
        public List<string> EnfermedadesCompatibles
        {
            get => _enfermedadesCompatibles;
            set => SetProperty(ref _enfermedadesCompatibles, value);
        }

        public ICommand CargarRecetaCommand { get; }
        public ICommand VolverCommand { get; }

        public DetalleRecetaViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            CargarRecetaCommand = new Command<int>(async (id) => await CargarRecetaAsync(id));
            VolverCommand = new Command(async () => await VolverAsync());
        }

        private async Task CargarRecetaAsync(int recetaId)
        {
            try
            {
                // Obtener receta
                Receta = await _databaseService.ObtenerRecetaPorIdAsync(recetaId);

                if (Receta != null)
                {
                    // Obtener ingredientes
                    //Ingredientes = await _databaseService.ObtenerIngredientesDeRecetaAsync(recetaId);

                    // Obtener enfermedades compatibles
                    EnfermedadesCompatibles = await _databaseService.ObtenerEnfermedadesDeRecetaAsync(recetaId);
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"Error al cargar receta: {ex.Message}", "OK");
            }
        }

        private async Task VolverAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}