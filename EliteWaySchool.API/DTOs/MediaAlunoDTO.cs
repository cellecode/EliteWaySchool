namespace EliteWaySchool.API.DTOs
{
    // Resposta do endpoint de regra de negócio: GET api/Alunos/{id}/media
    public class MediaAlunoDTO
    {
        public int AlunoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public int QuantidadeNotas { get; set; }
        public decimal? Media { get; set; }
        public decimal MediaMinima { get; set; }
        public string Situacao { get; set; } = string.Empty;   // Aprovado | Reprovado | Sem notas
        public List<MediaDisciplinaDTO> Disciplinas { get; set; } = new();
    }

    public class MediaDisciplinaDTO
    {
        public int DisciplinaId { get; set; }
        public string Disciplina { get; set; } = string.Empty;
        public List<decimal> Notas { get; set; } = new();
        public decimal Media { get; set; }
        public string Situacao { get; set; } = string.Empty;
    }
}
