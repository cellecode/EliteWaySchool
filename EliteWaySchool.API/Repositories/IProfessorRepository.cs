using EliteWaySchool.API.Models;

namespace EliteWaySchool.API.Repositories
{
    public interface IProfessorRepository
    {
        Task<IEnumerable<Professor>> ListarTodos();
        Task<Professor?> BuscarPorId(int id);
        Task<Professor?> BuscarComTurmas(int id);
        Task Adicionar(Professor professor);
        Task Atualizar(Professor professor);
        Task Remover(Professor professor);
    }
}
