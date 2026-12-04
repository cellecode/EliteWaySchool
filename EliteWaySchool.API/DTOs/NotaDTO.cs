using System.ComponentModel.DataAnnotations;

namespace EliteWaySchool.API.DTOs
{
    public class NotaDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Aluno inválido")]
        public int AlunoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Disciplina inválida")]
        public int DisciplinaId { get; set; }

        [Range(1, 4, ErrorMessage = "O bimestre deve ser de 1 a 4")]
        public int Bimestre { get; set; }

        [Range(0, 10, ErrorMessage = "A nota deve ser entre 0 e 10")]
        public decimal Valor { get; set; }
    }
}
