using EliteWaySchool.API.Models;

namespace EliteWaySchool.API.Repositories
{
    public interface ITurmaRepository
    {
        Task<IEnumerable<Turma>> ListarTodos();
        Task<Turma?> BuscarPorId(int id);
        Task Adicionar(Turma turma);
        Task Atualizar(Turma turma);
        Task Remover(Turma turma);
    }
}
