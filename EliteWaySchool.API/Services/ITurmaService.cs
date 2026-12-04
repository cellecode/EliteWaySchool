using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Models;

namespace EliteWaySchool.API.Services
{
    public interface ITurmaService
    {
        Task<IEnumerable<Turma>> ListarTodos();
        Task<Turma> Criar(TurmaDTO dto);
        Task Atualizar(int id, TurmaDTO dto);
        Task Remover(int id);
    }
}
