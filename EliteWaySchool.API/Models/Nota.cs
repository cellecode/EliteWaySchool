namespace EliteWaySchool.API.Models
{
    public class Nota
    {
        public int Id { get; set; }

        public decimal Valor { get; set; }      // 0 a 10

        public int Bimestre { get; set; }       // 1 a 4

        public DateTime DataLancamento { get; set; } = DateTime.UtcNow;

        // Chave estrangeira -> Aluno dono da nota
        public int AlunoId { get; set; }
        public Aluno? Aluno { get; set; }

        // Chave estrangeira -> Disciplina da nota
        public int DisciplinaId { get; set; }
        public Disciplina? Disciplina { get; set; }
    }
}
