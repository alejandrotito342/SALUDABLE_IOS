using SQLite;

namespace SALUDABLE_IOS.Models
{
    [Table("Ingredientes")]
    public class Ingrediente
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Nombre { get; set; }
    }
}