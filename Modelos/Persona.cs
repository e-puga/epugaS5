using SQLite;

namespace epugaS5.Modelos
{
    [Table("persona")]

    public class Persona
    { 
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(50)]
        public string Name { get; set; }    
    }
}
