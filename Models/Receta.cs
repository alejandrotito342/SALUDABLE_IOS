using System.Collections.Generic;

namespace SALUDABLE_IOS.Models
{
    public class Receta
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Ingredientes { get; set; }

        public string PaisOrigen { get; set; }
        public string Instrucciones { get; set; }
        public string Categoria { get; set; }
        public string TiempoPreparacion { get; set; }
        public int Dificultad { get; set; }
        public string ImagenUrl { get; set; }

        public Receta()
        {
            // Opcional: inicializar si es necesario
        }

        // Propiedades adicionales para mostrar
        public string DificultadTexto => Dificultad switch
        {
            1 => "Fácil",
            2 => "Medio",
            3 => "Difícil",
            _ => "Fácil"
        };

        public string DificultadEstrellas => Dificultad switch
        {
            1 => "★☆☆",
            2 => "★★☆",
            3 => "★★★",
            _ => "★☆☆"
        };
    }
}