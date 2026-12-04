using EliteWaySchool.API.Models;

namespace EliteWaySchool.API.Repositories
{
    public interface INotaRepository
    {
        Task<IEnumerable<Nota>> ListarPorAluno(int alunoId);
        Task<Nota?> BuscarPorId(int id);
        Task<bool> ExisteNotaNoBimestre(int alunoId, int disciplinaId, int bimestre, int? ignorarId = null);
        Task Adicionar(Nota nota);
        Task Atualizar(Nota nota);
        Task Remover(Nota nota);
    }
}
