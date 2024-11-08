using System.ComponentModel.DataAnnotations;

namespace DB.Models
{
    public class State
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(350)]
        public string Name { get; set; }
        [MaxLength(350)]
        public string Abbreviation { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Municipalitie> Municipalities { get; set; } = new List<Municipalitie>();
    }
}
