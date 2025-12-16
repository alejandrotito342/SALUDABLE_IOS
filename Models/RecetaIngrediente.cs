using SQLite;

namespace SALUDABLE_IOS.Models
{
    [Table("RecetaIngrediente")]
    public class RecetaIngrediente
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int RecetaId { get; set; }
        public int IngredienteId { get; set; }

        [MaxLength(50)]
        public string Cantidad { get; set; }
    }
}