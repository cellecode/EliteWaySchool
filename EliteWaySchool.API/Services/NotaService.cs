using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Models;
using EliteWaySchool.API.Repositories;

namespace EliteWaySchool.API.Services
{
    public class NotaService : INotaService
    {
        private readonly INotaRepository _repository;
        private readonly IAlunoRepository _alunoRepository;
        private readonly IDisciplinaRepository _disciplinaRepository;

        public NotaService(INotaRepository repository,
                           IAlunoRepository alunoRepository,
                           IDisciplinaRepository disciplinaRepository)
        {
            _repository = repository;
            _alunoRepository = alunoRepository;
            _disciplinaRepository = disciplinaRepository;
        }

        public async Task<IEnumerable<Nota>> ListarPorAluno(int alunoId)
        {
            if (await _alunoRepository.BuscarPorId(alunoId) == null)
                throw new NaoEncontradoException("Aluno não encontrado");

            return await _repository.ListarPorAluno(alunoId);
        }

        public async Task<Nota> Lancar(NotaDTO dto)
        {
            await Validar(dto);

            var nota = new Nota
            {
                AlunoId = dto.AlunoId,
                DisciplinaId = dto.DisciplinaId,
                Bimestre = dto.Bimestre,
                Valor = Math.Round(dto.Valor, 2),
                DataLancamento = DateTime.UtcNow
            };

            await _repository.Adicionar(nota);
            return nota;
        }

        public async Task Atualizar(int id, NotaDTO dto)
        {
            var nota = await _repository.BuscarPorId(id)
                ?? throw new NaoEncontradoException("Nota não encontrada");

            await Validar(dto, id);

            nota.AlunoId = dto.AlunoId;
            nota.DisciplinaId = dto.DisciplinaId;
            nota.Bimestre = dto.Bimestre;
            nota.Valor = Math.Round(dto.Valor, 2);
            nota.DataLancamento = DateTime.UtcNow;

            await _repository.Atualizar(nota);
        }

        public async Task Remover(int id)
        {
            var nota = await _repository.BuscarPorId(id)
                ?? throw new NaoEncontradoException("Nota não encontrada");
            await _repository.Remover(nota);
        }

        private async Task Validar(NotaDTO dto, int? id = null)
        {
            if (dto.Valor < 0 || dto.Valor > 10)
                throw new RegraNegocioException("A nota deve ser entre 0 e 10");

            if (await _alunoRepository.BuscarPorId(dto.AlunoId) == null)
                throw new RegraNegocioException("Aluno informado não existe");

            if (await _disciplinaRepository.BuscarPorId(dto.DisciplinaId) == null)
                throw new RegraNegocioException("Disciplina informada não existe");

            if (await _repository.ExisteNotaNoBimestre(dto.AlunoId, dto.DisciplinaId, dto.Bimestre, id))
                throw new RegraNegocioException($"O aluno já tem nota lançada nessa disciplina no {dto.Bimestre}º bimestre");
        }
    }
}
