using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Models;
using EliteWaySchool.API.Repositories;

namespace EliteWaySchool.API.Services
{
    public class DisciplinaService : IDisciplinaService
    {
        private readonly IDisciplinaRepository _repository;

        public DisciplinaService(IDisciplinaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Disciplina>> ListarTodos() =>
            await _repository.ListarTodos();

        public async Task<Disciplina> Criar(DisciplinaDTO dto)
        {
            if (await _repository.ExisteNome(dto.Nome.Trim()))
                throw new RegraNegocioException("Já existe uma disciplina com esse nome");

            var disciplina = new Disciplina { Nome = dto.Nome.Trim(), CargaHoraria = dto.CargaHoraria };
            await _repository.Adicionar(disciplina);
            return disciplina;
        }

        public async Task Atualizar(int id, DisciplinaDTO dto)
        {
            var disciplina = await _repository.BuscarPorId(id)
                ?? throw new NaoEncontradoException("Disciplina não encontrada");

            if (await _repository.ExisteNome(dto.Nome.Trim(), id))
                throw new RegraNegocioException("Já existe uma disciplina com esse nome");

            disciplina.Nome = dto.Nome.Trim();
            disciplina.CargaHoraria = dto.CargaHoraria;
            await _repository.Atualizar(disciplina);
        }

        public async Task Remover(int id)
        {
            var disciplina = await _repository.BuscarPorId(id)
                ?? throw new NaoEncontradoException("Disciplina não encontrada");

            if (await _repository.EstaEmUso(id))
                throw new RegraNegocioException("Disciplina possui notas ou turmas vinculadas e não pode ser removida");

            await _repository.Remover(disciplina);
        }
    }
}
