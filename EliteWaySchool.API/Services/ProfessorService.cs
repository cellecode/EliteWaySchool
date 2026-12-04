using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Models;
using EliteWaySchool.API.Repositories;

namespace EliteWaySchool.API.Services
{
    public class ProfessorService : IProfessorService
    {
        private readonly IProfessorRepository _repository;
        private readonly IPessoaRepository _pessoaRepository;

        public ProfessorService(IProfessorRepository repository, IPessoaRepository pessoaRepository)
        {
            _repository = repository;
            _pessoaRepository = pessoaRepository;
        }

        public async Task<IEnumerable<Professor>> ListarTodos() =>
            await _repository.ListarTodos();

        public async Task<Professor> BuscarComTurmas(int id) =>
            await _repository.BuscarComTurmas(id)
                ?? throw new NaoEncontradoException("Professor não encontrado");

        public async Task<Professor> Criar(ProfessorDTO dto)
        {
            await ValidarDados(dto);

            var professor = new Professor
            {
                Nome = dto.Nome.Trim(),
                Email = dto.Email.Trim().ToLower(),
                Cpf = dto.Cpf.Trim(),
                DataNascimento = dto.DataNascimento,
                Formacao = dto.Formacao.Trim()
            };

            await _repository.Adicionar(professor);
            return professor;
        }

        public async Task Atualizar(int id, ProfessorDTO dto)
        {
            var professor = await _repository.BuscarPorId(id)
                ?? throw new NaoEncontradoException("Professor não encontrado");

            await ValidarDados(dto, id);

            professor.Nome = dto.Nome.Trim();
            professor.Email = dto.Email.Trim().ToLower();
            professor.Cpf = dto.Cpf.Trim();
            professor.DataNascimento = dto.DataNascimento;
            professor.Formacao = dto.Formacao.Trim();

            await _repository.Atualizar(professor);
        }

        public async Task Remover(int id)
        {
            var professor = await _repository.BuscarComTurmas(id)
                ?? throw new NaoEncontradoException("Professor não encontrado");

            if (professor.Turmas.Any())
                throw new RegraNegocioException("Não é possível remover um professor que possui turmas");

            await _repository.Remover(professor);
        }

        private async Task ValidarDados(ProfessorDTO dto, int? id = null)
        {
            if (dto.DataNascimento.Date >= DateTime.Today)
                throw new RegraNegocioException("A data de nascimento deve ser no passado");

            if (await _pessoaRepository.ExisteEmail(dto.Email.Trim().ToLower(), id))
                throw new RegraNegocioException("Esse e-mail já está cadastrado");

            if (await _pessoaRepository.ExisteCpf(dto.Cpf.Trim(), id))
                throw new RegraNegocioException("Esse CPF já está cadastrado");
        }
    }
}
