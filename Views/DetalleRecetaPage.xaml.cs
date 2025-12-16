using Microsoft.Maui.Controls;
using SALUDABLE_IOS.Models;
using SALUDABLE_IOS.Services;
using System.Collections.ObjectModel;

namespace SALUDABLE_IOS.Views
{
    [QueryProperty(nameof(RecetaId), "id")]
    public partial class DetalleRecetaPage : ContentPage
    {
        private string _recetaId;
        public string RecetaId
        {
            get => _recetaId;
            set
            {
                _recetaId = value;
                CargarReceta();
            }
        }

        private RecetaService _recetaService;
        private ObservableCollection<string> _ingredientes;

        public DetalleRecetaPage()
        {
            InitializeComponent();
            _recetaService = new RecetaService();
            _ingredientes = new ObservableCollection<string>();
            ListaIngredientes.ItemsSource = _ingredientes;
        }

        private void CargarReceta()
        {
            
        }

        private async void OnVolverClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}