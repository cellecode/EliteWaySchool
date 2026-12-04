using System.ComponentModel.DataAnnotations;

namespace EliteWaySchool.API.Models
{
    public class Disciplina
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string Nome { get; set; } = string.Empty;

        public int CargaHoraria { get; set; }
    }
}
