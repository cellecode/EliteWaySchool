using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Models;

namespace EliteWaySchool.API.Services
{
    public interface IProfessorService
    {
        Task<IEnumerable<Professor>> ListarTodos();
        Task<Professor> BuscarComTurmas(int id);
        Task<Professor> Criar(ProfessorDTO dto);
        Task Atualizar(int id, ProfessorDTO dto);
        Task Remover(int id);
    }
}
