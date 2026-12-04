using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Models;

namespace EliteWaySchool.API.Services
{
    public interface IDisciplinaService
    {
        Task<IEnumerable<Disciplina>> ListarTodos();
        Task<Disciplina> Criar(DisciplinaDTO dto);
        Task Atualizar(int id, DisciplinaDTO dto);
        Task Remover(int id);
    }
}
