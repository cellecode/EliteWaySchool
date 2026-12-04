using EliteWaySchool.API.Models;

namespace EliteWaySchool.API.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> BuscarPorNome(string nomeUsuario);
        Task Adicionar(Usuario usuario);
    }
}
