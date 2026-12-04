namespace EliteWaySchool.API.Models
{
    // Usuário que acessa o sistema (secretaria/coordenação). Senha guardada com hash.
    public class Usuario
    {
        public int Id { get; set; }
        public string NomeUsuario { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }
}
