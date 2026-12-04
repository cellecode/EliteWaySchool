using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EliteWaySchool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunosController : ControllerBase
    {
        private readonly IAlunoService _service;
        private readonly INotaService _notaService;

        public AlunosController(IAlunoService service, INotaService notaService)
        {
            _service = service;
            _notaService = notaService;
        }

        // GET api/Alunos -> lista com média e situação (alimenta a tabela da tela)
        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ListarTodos());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPorId(int id) => Ok(await _service.BuscarPorId(id));

        // GET api/Alunos/5/media -> REGRA DE NEGÓCIO: média + Aprovado/Reprovado
        [HttpGet("{id}/media")]
        public async Task<IActionResult> GetMedia(int id) => Ok(await _service.CalcularMedia(id));

        // GET api/Alunos/5/notas -> notas do aluno (relação Aluno 1:N Notas)
        [HttpGet("{id}/notas")]
        public async Task<IActionResult> GetNotas(int id) => Ok(await _notaService.ListarPorAluno(id));

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post(AlunoDTO dto)
        {
            var aluno = await _service.Criar(dto);
            return CreatedAtAction(nameof(GetPorId), new { id = aluno.Id },
                new { mensagem = "Aluno cadastrado com sucesso", id = aluno.Id });
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, AlunoDTO dto)
        {
            await _service.Atualizar(id, dto);
            return Ok(new { mensagem = "Aluno atualizado com sucesso" });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Remover(id);
            return Ok(new { mensagem = "Aluno removido com sucesso" });
        }
    }
}
