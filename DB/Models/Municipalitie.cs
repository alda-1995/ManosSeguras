using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Models
{
    public class Municipalitie
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(350)]
        public string Name { get; set; }
        [MaxLength(350)]
        public bool IsActive { get; set; }
        [MaxLength(350)]
        public string Slug { get; set; }

        [ForeignKey(nameof(State))]
        public int StateId { get; set; }
        public State State { get; set; }
    }
}
