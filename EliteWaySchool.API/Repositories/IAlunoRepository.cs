using EliteWaySchool.API.Models;

namespace EliteWaySchool.API.Repositories
{
    public interface IAlunoRepository
    {
        Task<IEnumerable<Aluno>> ListarTodosComNotas();
        Task<Aluno?> BuscarPorId(int id);
        Task<Aluno?> BuscarComNotas(int id);
        Task<bool> ExisteMatricula(string matricula, int? ignorarId = null);
        Task Adicionar(Aluno aluno);
        Task Atualizar(Aluno aluno);
        Task Remover(Aluno aluno);
    }
}
