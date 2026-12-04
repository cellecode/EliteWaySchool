namespace EliteWaySchool.API.DTOs
{
    
    public class AlunoResponseDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string Matricula { get; set; } = string.Empty;
        public int QuantidadeNotas { get; set; }
        public decimal? Media { get; set; }
        public string Situacao { get; set; } = string.Empty;
    }
}
