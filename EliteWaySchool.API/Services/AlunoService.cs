using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Models;
using EliteWaySchool.API.Repositories;

namespace EliteWaySchool.API.Services
{
    public class AlunoService : IAlunoService
    {
        // Média mínima para aprovação na Elite Way School
        public const decimal MEDIA_APROVACAO = 7.0m;

        private readonly IAlunoRepository _repository;
        private readonly IPessoaRepository _pessoaRepository;

        public AlunoService(IAlunoRepository repository, IPessoaRepository pessoaRepository)
        {
            _repository = repository;
            _pessoaRepository = pessoaRepository;
        }

        // ---------------- REGRA DE NEGÓCIO ----------------
        // Média aritmética das notas. Média >= 7,0 => Aprovado; abaixo => Reprovado.
        public static decimal? Media(IEnumerable<Nota> notas)
        {
            var lista = notas.ToList();
            if (lista.Count == 0) return null;
            return Math.Round(lista.Average(n => n.Valor), 2);
        }

        public static string Situacao(decimal? media)
        {
            if (media == null) return "Sem notas";
            return media >= MEDIA_APROVACAO ? "Aprovado" : "Reprovado";
        }

        public async Task<MediaAlunoDTO> CalcularMedia(int alunoId)
        {
            var aluno = await _repository.BuscarComNotas(alunoId)
                ?? throw new NaoEncontradoException("Aluno não encontrado");

            var media = Media(aluno.Notas);

            // Detalhe por disciplina (boletim)
            var porDisciplina = aluno.Notas
                .GroupBy(n => new { n.DisciplinaId, Nome = n.Disciplina?.Nome ?? "" })
                .Select(g =>
                {
                    var mediaDisciplina = Media(g)!.Value;
                    return new MediaDisciplinaDTO
                    {
                        DisciplinaId = g.Key.DisciplinaId,
                        Disciplina = g.Key.Nome,
                        Notas = g.OrderBy(n => n.Bimestre).Select(n => n.Valor).ToList(),
                        Media = mediaDisciplina,
                        Situacao = Situacao(mediaDisciplina)
                    };
                })
                .OrderBy(d => d.Disciplina)
                .ToList();

            return new MediaAlunoDTO
            {
                AlunoId = aluno.Id,
                Nome = aluno.Nome,
                Matricula = aluno.Matricula,
                QuantidadeNotas = aluno.Notas.Count,
                Media = media,
                MediaMinima = MEDIA_APROVACAO,
                Situacao = Situacao(media),
                Disciplinas = porDisciplina
            };
        }

        // ---------------- CRUD ----------------
        public async Task<IEnumerable<AlunoResponseDTO>> ListarTodos()
        {
            var alunos = await _repository.ListarTodosComNotas();
            return alunos.Select(ParaResposta);
        }

        public async Task<AlunoResponseDTO> BuscarPorId(int id)
        {
            var aluno = await _repository.BuscarComNotas(id)
                ?? throw new NaoEncontradoException("Aluno não encontrado");
            return ParaResposta(aluno);
        }

        public async Task<Aluno> Criar(AlunoDTO dto)
        {
            await ValidarDados(dto);

            var aluno = new Aluno
            {
                Nome = dto.Nome.Trim(),
                Email = dto.Email.Trim().ToLower(),
                Cpf = dto.Cpf.Trim(),
                DataNascimento = dto.DataNascimento,
                Matricula = dto.Matricula.Trim()
            };

            await _repository.Adicionar(aluno);
            return aluno;
        }

        public async Task Atualizar(int id, AlunoDTO dto)
        {
            var aluno = await _repository.BuscarPorId(id)
                ?? throw new NaoEncontradoException("Aluno não encontrado");

            await ValidarDados(dto, id);

            aluno.Nome = dto.Nome.Trim();
            aluno.Email = dto.Email.Trim().ToLower();
            aluno.Cpf = dto.Cpf.Trim();
            aluno.DataNascimento = dto.DataNascimento;
            aluno.Matricula = dto.Matricula.Trim();

            await _repository.Atualizar(aluno);
        }

        public async Task Remover(int id)
        {
            var aluno = await _repository.BuscarPorId(id)
                ?? throw new NaoEncontradoException("Aluno não encontrado");
            await _repository.Remover(aluno);
        }

        // ---------------- auxiliares ----------------
        private async Task ValidarDados(AlunoDTO dto, int? id = null)
        {
            if (dto.DataNascimento.Date >= DateTime.Today)
                throw new RegraNegocioException("A data de nascimento deve ser no passado");

            if (await _repository.ExisteMatricula(dto.Matricula.Trim(), id))
                throw new RegraNegocioException("Já existe um aluno com essa matrícula");

            if (await _pessoaRepository.ExisteEmail(dto.Email.Trim().ToLower(), id))
                throw new RegraNegocioException("Esse e-mail já está cadastrado");

            if (await _pessoaRepository.ExisteCpf(dto.Cpf.Trim(), id))
                throw new RegraNegocioException("Esse CPF já está cadastrado");
        }

        private static AlunoResponseDTO ParaResposta(Aluno aluno)
        {
            var media = Media(aluno.Notas);
            return new AlunoResponseDTO
            {
                Id = aluno.Id,
                Nome = aluno.Nome,
                Email = aluno.Email,
                Cpf = aluno.Cpf,
                DataNascimento = aluno.DataNascimento,
                Matricula = aluno.Matricula,
                QuantidadeNotas = aluno.Notas.Count,
                Media = media,
                Situacao = Situacao(media)
            };
        }
    }
}
