using SQLite;
using SALUDABLE_IOS.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SALUDABLE_IOS.Services
{
    // Clase auxiliar para mapear ingredientes con cantidad
    internal class IngredienteCantidad
    {
        public string Nombre { get; set; }
        public string Cantidad { get; set; }
    }

    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        // Constructor vacío
        public DatabaseService()
        {
            // La inicialización se hace con InitializeAsync()
        }

        /// <summary>
        /// Debes llamar a este método antes de usar cualquier funcionalidad del servicio
        /// </summary>
        public async Task InitializeAsync()
        {
            if (_database != null)
                return;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "recetas.db3");
            _database = new SQLiteAsyncConnection(databasePath);

            // Crear tablas
            await _database.CreateTableAsync<Receta>();
            await _database.CreateTableAsync<Ingrediente>();
            await _database.CreateTableAsync<Enfermedad>();
            await _database.CreateTableAsync<RecetaIngrediente>();

            // Insertar datos iniciales solo la primera vez
            await InsertarDatosInicialesAsync();
        }

        private async Task InsertarDatosInicialesAsync()
        {
            try
            {
                var count = await _database.Table<Receta>().CountAsync();
                if (count > 0)
                    return; // Ya hay datos

                // === RECETAS (sin Id manual) ===
                var recetas = new List<Receta>
                {
                    new Receta
                    {
                        Nombre = "Sopa de avena con zanahoria",
                        PaisOrigen = "Perú",
                        Descripcion = "Sopa suave y nutritiva, ideal para desayunos saludables.",
                        Instrucciones = "1. Lava y ralla una zanahoria.\n2. Cocina 3 cdas avena con la zanahoria en 3 tazas agua 10 min.\n3. Sal al gusto.",
                        ImagenUrl = "receta1.jpg",
                        Categoria = "Desayuno",
                        TiempoPreparacion = "15 min",
                        Dificultad = 1
                    },
                    new Receta
                    {
                        Nombre = "Arroz con zanahoria y pollo",
                        PaisOrigen = "Perú",
                        Descripcion = "Plato completo con proteínas y vegetales.",
                        Instrucciones = "1. Cocina 1 taza arroz.\n2. Agrega zanahoria rallada a media cocción.\n3. Mezcla pollo desmenuzado.",
                        ImagenUrl = "receta2.jpg",
                        Categoria = "Almuerzo",
                        TiempoPreparacion = "30 min",
                        Dificultad = 2
                    },
                    new Receta
                    {
                        Nombre = "Puré de papa con aceite de oliva",
                        PaisOrigen = "Perú",
                        Descripcion = "Acompañamiento suave y saludable.",
                        Instrucciones = "1. Hierve 3 papas.\n2. Aplasta con aceite de oliva y sal.",
                        ImagenUrl = "receta3.jpg",
                        Categoria = "Acompañamiento",
                        TiempoPreparacion = "20 min",
                        Dificultad = 1
                    },
                    new Receta
                    {
                        Nombre = "Ensalada de quinua con pepino",
                        PaisOrigen = "Perú",
                        Descripcion = "Ensalada fresca y rica en proteínas.",
                        Instrucciones = "1. Cocina 1 taza quinua.\n2. Mezcla con pepino, zanahoria rallada, limón y sal.",
                        ImagenUrl = "receta4.jpg",
                        Categoria = "Ensalada",
                        TiempoPreparacion = "25 min",
                        Dificultad = 1
                    },
                    new Receta
                    {
                        Nombre = "Verduras al vapor",
                        PaisOrigen = "Perú",
                        Descripcion = "Acompañamiento ligero lleno de vitaminas.",
                        Instrucciones = "1. Cocina al vapor brócoli, zanahoria y zapallito 15 min.\n2. Sal y aceite.",
                        ImagenUrl = "receta5.jpg",
                        Categoria = "Acompañamiento",
                        TiempoPreparacion = "15 min",
                        Dificultad = 1
                    }
                };

                await _database.InsertAllAsync(recetas);

                // === INGREDIENTES ===
                var ingredientes = new List<Ingrediente>
                {
                    new Ingrediente { Nombre = "Avena" },
                    new Ingrediente { Nombre = "Zanahoria" },
                    new Ingrediente { Nombre = "Agua" },
                    new Ingrediente { Nombre = "Sal" },
                    new Ingrediente { Nombre = "Arroz blanco" },
                    new Ingrediente { Nombre = "Pechuga de pollo" },
                    new Ingrediente { Nombre = "Papa" },
                    new Ingrediente { Nombre = "Aceite de oliva" },
                    new Ingrediente { Nombre = "Quinua" },
                    new Ingrediente { Nombre = "Pepino" }
                };
                await _database.InsertAllAsync(ingredientes);

                // === ENFERMEDADES ===
                var enfermedades = new List<Enfermedad>
                {
                    new Enfermedad { Nombre = "Gastritis" },
                    new Enfermedad { Nombre = "Diabetes" },
                    new Enfermedad { Nombre = "Colesterol alto" },
                    new Enfermedad { Nombre = "Hipertensión" },
                    new Enfermedad { Nombre = "Anemia" }
                };
                await _database.InsertAllAsync(enfermedades);

                // === RELACIONES RECETA-INGREDIENTE ===
                var relaciones = new List<RecetaIngrediente>
                {
                    new RecetaIngrediente { RecetaId = 1, IngredienteId = 1, Cantidad = "3 cdas" },
                    new RecetaIngrediente { RecetaId = 1, IngredienteId = 2, Cantidad = "1 unidad" },
                    new RecetaIngrediente { RecetaId = 1, IngredienteId = 3, Cantidad = "3 tazas" },
                    new RecetaIngrediente { RecetaId = 1, IngredienteId = 4, Cantidad = "pizca" },

                    new RecetaIngrediente { RecetaId = 2, IngredienteId = 5, Cantidad = "1 taza" },
                    new RecetaIngrediente { RecetaId = 2, IngredienteId = 2, Cantidad = "1 unidad" },
                    new RecetaIngrediente { RecetaId = 2, IngredienteId = 6, Cantidad = "1 pechuga" }
                };
                await _database.InsertAllAsync(relaciones);

                // Rellenar el campo string Ingredientes en cada receta
                await ActualizarIngredientesTextoEnRecetasAsync();

                System.Diagnostics.Debug.WriteLine("Datos iniciales insertados correctamente");
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error insertando datos iniciales: {ex.Message}");
            }
        }

        // Actualiza el campo string Ingredientes en todas las recetas
        private async Task ActualizarIngredientesTextoEnRecetasAsync()
        {
            var recetas = await _database.Table<Receta>().ToListAsync();
            foreach (var receta in recetas)
            {
                var texto = await GenerarTextoIngredientesAsync(receta.Id);
                receta.Ingredientes = texto;
                await _database.UpdateAsync(receta);
            }
        }

        // Genera el texto formateado de ingredientes (ej: "• 3 cdas Avena")
        private async Task<string> GenerarTextoIngredientesAsync(int recetaId)
        {
            var query = @"
                SELECT i.Nombre, ri.Cantidad
                FROM RecetaIngrediente ri
                INNER JOIN Ingrediente i ON ri.IngredienteId = i.Id
                WHERE ri.RecetaId = ?";

            var resultados = await _database.QueryAsync<IngredienteCantidad>(query, recetaId);
            if (!resultados.Any())
                return "No hay ingredientes registrados";

            var lineas = resultados.Select(r => $"• {r.Cantidad} {r.Nombre}");
            return string.Join("\n", lineas);
        }

        // ==================== MÉTODOS PÚBLICOS ====================

        public async Task<List<Receta>> ObtenerTodasRecetasAsync()
        {
            try
            {
                var recetas = await _database.Table<Receta>().ToListAsync();

                // Refrescamos el texto de ingredientes
                foreach (var receta in recetas)
                {
                    receta.Ingredientes = await GenerarTextoIngredientesAsync(receta.Id);
                }

                return recetas;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo recetas: {ex.Message}");
                return new List<Receta>();
            }
        }

        public async Task<Receta> ObtenerRecetaPorIdAsync(int id)
        {
            try
            {
                var receta = await _database.Table<Receta>().FirstOrDefaultAsync(r => r.Id == id);
                if (receta != null)
                {
                    receta.Ingredientes = await GenerarTextoIngredientesAsync(id);
                }
                return receta;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo receta {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Receta>> BuscarRecetasPorIngredienteAsync(string ingrediente)
        {
            try
            {
                var query = @"
                    SELECT DISTINCT r.*
                    FROM Receta r
                    INNER JOIN RecetaIngrediente ri ON r.Id = ri.RecetaId
                    INNER JOIN Ingrediente i ON ri.IngredienteId = i.Id
                    WHERE i.Nombre LIKE ?";

                var recetas = await _database.QueryAsync<Receta>(query, $"%{ingrediente}%");

                foreach (var receta in recetas)
                {
                    receta.Ingredientes = await GenerarTextoIngredientesAsync(receta.Id);
                }

                return recetas;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error buscando por ingrediente: {ex.Message}");
                return new List<Receta>();
            }
        }

        public async Task<List<string>> ObtenerEnfermedadesDeRecetaAsync(int recetaId)
        {
            // Placeholder para cuando implementes la relación con enfermedades
            return new List<string>();
        }
    }
}