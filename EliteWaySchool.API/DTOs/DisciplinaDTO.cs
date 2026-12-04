using System.ComponentModel.DataAnnotations;

namespace EliteWaySchool.API.DTOs
{
    public class DisciplinaDTO
    {
        [Required(ErrorMessage = "O nome da disciplina é obrigatório")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 80 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Range(1, 400, ErrorMessage = "A carga horária deve ser entre 1 e 400 horas")]
        public int CargaHoraria { get; set; }
    }
}
