using EliteWaySchool.API.Models;

namespace EliteWaySchool.API.Repositories
{
    public interface IDisciplinaRepository
    {
        Task<IEnumerable<Disciplina>> ListarTodos();
        Task<Disciplina?> BuscarPorId(int id);
        Task<bool> ExisteNome(string nome, int? ignorarId = null);
        Task<bool> EstaEmUso(int id);
        Task Adicionar(Disciplina disciplina);
        Task Atualizar(Disciplina disciplina);
        Task Remover(Disciplina disciplina);
    }
}
