using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Models;

namespace EliteWaySchool.API.Services
{
    public interface INotaService
    {
        Task<IEnumerable<Nota>> ListarPorAluno(int alunoId);
        Task<Nota> Lancar(NotaDTO dto);
        Task Atualizar(int id, NotaDTO dto);
        Task Remover(int id);
    }
}
