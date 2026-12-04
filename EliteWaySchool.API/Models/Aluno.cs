using System.ComponentModel.DataAnnotations;

namespace EliteWaySchool.API.Models
{
    public class Aluno : Pessoa
    {
        [MaxLength(20)]
        public string Matricula { get; set; } = string.Empty;

        // Relacionamento 1:N -> um aluno tem várias notas
        public ICollection<Nota> Notas { get; set; } = new List<Nota>();
    }
}
