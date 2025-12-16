using System;
using Microsoft.Maui.Controls;
using SALUDABLE_IOS.Models;
using SALUDABLE_IOS.Services;

namespace SALUDABLE_IOS.Views
{
    public partial class NuevaRecetaPage : ContentPage
    {
        private readonly RecetaService _recetaService;

        public NuevaRecetaPage()
        {
            InitializeComponent();
            _recetaService = new RecetaService();
            PickerCategoria.SelectedIndex = 0;
            PickerDificultad.SelectedIndex = 0;
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EntryNombre.Text))
            {
                await DisplayAlert("Error", "El nombre es obligatorio", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EditorDescripcion.Text))
            {
                await DisplayAlert("Error", "La descripción es obligatoria", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EditorIngredientes.Text))
            {
                await DisplayAlert("Error", "Los ingredientes son obligatorios", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EditorInstrucciones.Text))
            {
                await DisplayAlert("Error", "Las instrucciones son obligatorias", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EntryTiempo.Text))
            {
                await DisplayAlert("Error", "El tiempo de preparación es obligatorio", "OK");
                return;
            }

            try
            {
                int dificultad = PickerDificultad.SelectedIndex switch
                {
                    0 => 1, // Fácil
                    1 => 2, // Medio
                    2 => 3, // Difícil
                    _ => 1
                };

                var nuevaReceta = new Receta
                {
                    Id = await _recetaService.GetNextIdAsync(),
                    Nombre = EntryNombre.Text.Trim(),
                    Descripcion = EditorDescripcion.Text.Trim(),
                    Categoria = PickerCategoria.SelectedItem?.ToString() ?? "General",
                    TiempoPreparacion = EntryTiempo.Text.Trim(),
                    Dificultad = dificultad,
                    Ingredientes = EditorIngredientes.Text.Trim(),
                    Instrucciones = EditorInstrucciones.Text.Trim(),
                    ImagenUrl = EntryImagenUrl.Text?.Trim() ?? string.Empty
                };

                await _recetaService.GuardarRecetaAsync(nuevaReceta);
                await DisplayAlert("Éxito", "✅ Receta guardada", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"❌ No se pudo guardar: {ex.Message}", "OK");
            }
        }

        private async void OnCancelarClicked(object sender, EventArgs e)
        {
            bool confirmar = await DisplayAlert(
                "Cancelar",
                "¿Cancelar sin guardar?",
                "Sí, cancelar",
                "Continuar");

            if (confirmar) await Navigation.PopAsync();
        }
    }
}