using System.ComponentModel.DataAnnotations;

namespace EliteWaySchool.API.Models
{
    public class Professor : Pessoa
    {
        [MaxLength(80)]
        public string Formacao { get; set; } = string.Empty;

        // Relacionamento 1:N -> um professor tem várias turmas
        public ICollection<Turma> Turmas { get; set; } = new List<Turma>();
    }
}
