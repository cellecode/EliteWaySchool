using System.ComponentModel.DataAnnotations;

namespace EliteWaySchool.API.Models
{
    public class Turma
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;   // ex.: "1º Ano A"

        public int AnoLetivo { get; set; }

        [MaxLength(15)]
        public string Turno { get; set; } = string.Empty;  // Matutino, Vespertino, Noturno

        // Chave estrangeira -> Professor responsável pela turma
        public int ProfessorId { get; set; }
        public Professor? Professor { get; set; }

        // Chave estrangeira -> Disciplina ministrada na turma
        public int DisciplinaId { get; set; }
        public Disciplina? Disciplina { get; set; }
    }
}
