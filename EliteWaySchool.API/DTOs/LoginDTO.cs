using System.ComponentModel.DataAnnotations;

namespace EliteWaySchool.API.DTOs
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "O usuário é obrigatório")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória")]
        [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres")]
        public string Senha { get; set; } = string.Empty;
    }
}
