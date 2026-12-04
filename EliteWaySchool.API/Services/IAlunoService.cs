using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Models;

namespace EliteWaySchool.API.Services
{
    public interface IAlunoService
    {
        Task<IEnumerable<AlunoResponseDTO>> ListarTodos();
        Task<AlunoResponseDTO> BuscarPorId(int id);
        Task<Aluno> Criar(AlunoDTO dto);
        Task Atualizar(int id, AlunoDTO dto);
        Task Remover(int id);

        // REGRA DE NEGÓCIO: média do aluno + aprovado/reprovado
        Task<MediaAlunoDTO> CalcularMedia(int alunoId);
    }
}
