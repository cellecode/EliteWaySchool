using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EliteWaySchool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TurmasController : ControllerBase
    {
        private readonly ITurmaService _service;

        public TurmasController(ITurmaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ListarTodos());

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post(TurmaDTO dto)
        {
            var turma = await _service.Criar(dto);
            return Ok(new { mensagem = "Turma cadastrada com sucesso", id = turma.Id });
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, TurmaDTO dto)
        {
            await _service.Atualizar(id, dto);
            return Ok(new { mensagem = "Turma atualizada com sucesso" });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Remover(id);
            return Ok(new { mensagem = "Turma removida com sucesso" });
        }
    }
}
