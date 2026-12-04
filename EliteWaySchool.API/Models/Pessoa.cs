using System.ComponentModel.DataAnnotations;

namespace EliteWaySchool.API.Models
{
    // Classe base (abstrata) com os dados comuns de toda pessoa da escola.
    // Aluno e Professor HERDAM dela (POO: herança).
    // No banco, o EF Core grava as duas na mesma tabela "pessoas"
    // e usa a coluna "TipoPessoa" para saber quem é quem (estratégia TPH).
    public abstract class Pessoa
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(120)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(14)]
        public string Cpf { get; set; } = string.Empty;

        public DateTime DataNascimento { get; set; }
    }
}
