using System.Text.Json;
using SALUDABLE_IOS.Models;

namespace SALUDABLE_IOS.Services
{
    public class RecetaService
    {
        private List<Receta> _recetas;
        private readonly string _archivoPath;

        public RecetaService()
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            _archivoPath = Path.Combine(appDataPath, "recetas_saludables.json");
            CargarRecetas();
        }

        private void CargarRecetas()
        {
            if (File.Exists(_archivoPath))
            {
                var json = File.ReadAllText(_archivoPath);
                _recetas = JsonSerializer.Deserialize<List<Receta>>(json) ?? new List<Receta>();
            }
            else
            {
                _recetas = new List<Receta>();
                AgregarEjemplos();
            }
        }

        private void GuardarArchivo()
        {
            var json = JsonSerializer.Serialize(_recetas, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_archivoPath, json);
        }

        private void AgregarEjemplos()
        {
            _recetas.Add(new Receta
            {
                Id = 1,
                Nombre = "Ensalada César",
                Descripcion = "Ensalada fresca con pollo y aderezo especial",
                Categoria = "Ensalada",
                TiempoPreparacion = "20 minutos",
                Dificultad = 1,
                Ingredientes = "Lechuga romana\nPollo a la parrilla\nCrutones\nQueso parmesano\nAderezo César",
                Instrucciones = "1. Lavar y cortar la lechuga\n2. Cocinar el pollo\n3. Mezclar todo\n4. Agregar aderezo"
            });

            _recetas.Add(new Receta
            {
                Id = 2,
                Nombre = "Smoothie de frutas",
                Descripcion = "Bebida refrescante y saludable",
                Categoria = "Desayuno",
                TiempoPreparacion = "10 minutos",
                Dificultad = 1,
                Ingredientes = "1 plátano\n1 taza de fresas\n1/2 taza de yogur\n1/2 taza de leche de almendras\nMiel",
                Instrucciones = "1. Pelar el plátano\n2. Lavar las fresas\n3. Licuar todo\n4. Servir"
            });

            GuardarArchivo();
        }

        public Task<List<Receta>> GetRecetasAsync() => Task.FromResult(_recetas);

        public async Task GuardarRecetaAsync(Receta receta)
        {
            if (receta.Id == 0)
            {
                receta.Id = _recetas.Count > 0 ? _recetas.Max(r => r.Id) + 1 : 1;
                _recetas.Add(receta);
            }
            else
            {
                var index = _recetas.FindIndex(r => r.Id == receta.Id);
                if (index >= 0) _recetas[index] = receta;
            }

            GuardarArchivo();
            await Task.CompletedTask;
        }

        public async Task EliminarRecetaAsync(int id)
        {
            var receta = _recetas.FirstOrDefault(r => r.Id == id);
            if (receta != null)
            {
                _recetas.Remove(receta);
                GuardarArchivo();
            }
            await Task.CompletedTask;
        }

        public Task<int> GetNextIdAsync()
        {
            return Task.FromResult(_recetas.Count > 0 ? _recetas.Max(r => r.Id) + 1 : 1);
        }

        internal object ObtenerRecetaPorId(int id)
        {
            throw new NotImplementedException();
        }
    }
}