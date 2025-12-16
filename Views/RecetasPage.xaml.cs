using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;
using SALUDABLE_IOS.Models;
using SALUDABLE_IOS.Services;

namespace SALUDABLE_IOS.Views
{
    public partial class RecetasPage : ContentPage
    {
        private readonly RecetaService _recetaService;
        private ObservableCollection<Receta> _recetasFiltradas;
        private List<Receta> _todasRecetas;

        public RecetasPage()
        {
            InitializeComponent();

            _recetaService = new RecetaService();
            _todasRecetas = new List<Receta>();
            _recetasFiltradas = new ObservableCollection<Receta>();

            ListaRecetas.ItemsSource = _recetasFiltradas;
            CargarRecetas();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarRecetas();
        }

        private async void CargarRecetas()
        {
            try
            {
                ListaRecetas.IsVisible = false;
                _todasRecetas = await _recetaService.GetRecetasAsync();
                ActualizarListaFiltrada();
                ListaRecetas.IsVisible = true;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"❌ Error al cargar recetas: {ex.Message}", "OK");
                ListaRecetas.IsVisible = true;
            }
        }

        private void ActualizarListaFiltrada()
        {
            var textoBusqueda = Buscador?.Text?.ToLower() ?? string.Empty;
            _recetasFiltradas.Clear();

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                foreach (var receta in _todasRecetas)
                {
                    _recetasFiltradas.Add(receta);
                }
            }
            else
            {
                var filtradas = _todasRecetas
                    .Where(r =>
                        (r.Nombre?.ToLower().Contains(textoBusqueda) ?? false) ||
                        (r.Descripcion?.ToLower().Contains(textoBusqueda) ?? false) ||
                        (r.Categoria?.ToLower().Contains(textoBusqueda) ?? false) ||
                        (r.Ingredientes?.ToLower().Contains(textoBusqueda) ?? false))
                    .ToList();

                foreach (var receta in filtradas)
                {
                    _recetasFiltradas.Add(receta);
                }
            }
        }

        private async void OnAgregarRecetaClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new NuevaRecetaPage());
        }

        private async void OnEliminarRecetaClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var receta = (Receta)button.CommandParameter;

            if (receta == null) return;

            bool confirmar = await DisplayAlert(
                "Eliminar Receta",
                $"¿Estás seguro de eliminar '{receta.Nombre}'?",
                "Sí, eliminar",
                "Cancelar");

            if (confirmar)
            {
                try
                {
                    button.IsEnabled = false;
                    await _recetaService.EliminarRecetaAsync(receta.Id);
                    _todasRecetas.RemoveAll(r => r.Id == receta.Id);
                    ActualizarListaFiltrada();
                    await DisplayAlert("Éxito", "🗑️ Receta eliminada", "OK");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"❌ No se pudo eliminar: {ex.Message}", "OK");
                }
                finally
                {
                    button.IsEnabled = true;
                }
            }
        }

        private void OnBuscarTextoCambiado(object sender, TextChangedEventArgs e)
        {
            ActualizarListaFiltrada();
        }

        private async void OnRecetaSeleccionada(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is Receta receta)
            {
                string mensaje = $"🍽️ {receta.Nombre}\n\n" +
                               $"📝 {receta.Descripcion}\n\n" +
                               $"📁 Categoría: {receta.Categoria}\n" +
                               $"⏱️ Tiempo: {receta.TiempoPreparacion}\n" +
                               $"⭐ Dificultad: {receta.DificultadEstrellas} ({receta.DificultadTexto})\n\n" +
                               $"🛒 Ingredientes:\n{receta.Ingredientes}\n\n" +
                               $"👩‍🍳 Instrucciones:\n{receta.Instrucciones}";

                await DisplayAlert("Detalles", mensaje, "Cerrar");
                ListaRecetas.SelectedItem = null;
            }
        }

        private async void OnCargarRecetasClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Info", "🔄 Recargando recetas...", "OK");
            CargarRecetas();
        }

        private async void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            bool confirmar = await DisplayAlert(
                "Cerrar Sesión",
                "¿Estás seguro de cerrar sesión?",
                "Sí, cerrar",
                "Cancelar");

            if (confirmar)
            {
                await DisplayAlert("Info", "✅ Sesión cerrada", "OK");
            }
        }
    }
}