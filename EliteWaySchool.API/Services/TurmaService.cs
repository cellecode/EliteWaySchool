using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Models;
using EliteWaySchool.API.Repositories;

namespace EliteWaySchool.API.Services
{
    public class TurmaService : ITurmaService
    {
        private static readonly string[] TurnosValidos = { "Matutino", "Vespertino", "Noturno", "Integral" };

        private readonly ITurmaRepository _repository;
        private readonly IProfessorRepository _professorRepository;
        private readonly IDisciplinaRepository _disciplinaRepository;

        public TurmaService(ITurmaRepository repository,
                            IProfessorRepository professorRepository,
                            IDisciplinaRepository disciplinaRepository)
        {
            _repository = repository;
            _professorRepository = professorRepository;
            _disciplinaRepository = disciplinaRepository;
        }

        public async Task<IEnumerable<Turma>> ListarTodos() =>
            await _repository.ListarTodos();

        public async Task<Turma> Criar(TurmaDTO dto)
        {
            await Validar(dto);

            var turma = new Turma
            {
                Nome = dto.Nome.Trim(),
                AnoLetivo = dto.AnoLetivo,
                Turno = dto.Turno.Trim(),
                ProfessorId = dto.ProfessorId,
                DisciplinaId = dto.DisciplinaId
            };

            await _repository.Adicionar(turma);
            return turma;
        }

        public async Task Atualizar(int id, TurmaDTO dto)
        {
            var turma = await _repository.BuscarPorId(id)
                ?? throw new NaoEncontradoException("Turma não encontrada");

            await Validar(dto);

            turma.Nome = dto.Nome.Trim();
            turma.AnoLetivo = dto.AnoLetivo;
            turma.Turno = dto.Turno.Trim();
            turma.ProfessorId = dto.ProfessorId;
            turma.DisciplinaId = dto.DisciplinaId;

            await _repository.Atualizar(turma);
        }

        public async Task Remover(int id)
        {
            var turma = await _repository.BuscarPorId(id)
                ?? throw new NaoEncontradoException("Turma não encontrada");
            await _repository.Remover(turma);
        }

        private async Task Validar(TurmaDTO dto)
        {
            if (!TurnosValidos.Contains(dto.Turno.Trim()))
                throw new RegraNegocioException("Turno inválido. Use: Matutino, Vespertino, Noturno ou Integral");

            if (await _professorRepository.BuscarPorId(dto.ProfessorId) == null)
                throw new RegraNegocioException("Professor informado não existe");

            if (await _disciplinaRepository.BuscarPorId(dto.DisciplinaId) == null)
                throw new RegraNegocioException("Disciplina informada não existe");
        }
    }
}
