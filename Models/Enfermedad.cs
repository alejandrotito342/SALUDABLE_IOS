using SQLite;

namespace SALUDABLE_IOS.Models
{
    [Table("Enfermedades")]
    public class Enfermedad
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Nombre { get; set; }
    }
}