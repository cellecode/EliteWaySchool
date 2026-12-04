using System.ComponentModel.DataAnnotations;

namespace EliteWaySchool.API.DTOs
{
    public class TurmaDTO
    {
        [Required(ErrorMessage = "O nome da turma é obrigatório")]
        [StringLength(50, ErrorMessage = "O nome deve ter no máximo 50 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Range(2000, 2100, ErrorMessage = "Ano letivo inválido")]
        public int AnoLetivo { get; set; }

        [Required(ErrorMessage = "O turno é obrigatório")]
        public string Turno { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Professor inválido")]
        public int ProfessorId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Disciplina inválida")]
        public int DisciplinaId { get; set; }
    }
}
