using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EliteWaySchool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisciplinasController : ControllerBase
    {
        private readonly IDisciplinaService _service;

        public DisciplinasController(IDisciplinaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ListarTodos());

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post(DisciplinaDTO dto)
        {
            var disciplina = await _service.Criar(dto);
            return Ok(new { mensagem = "Disciplina cadastrada com sucesso", id = disciplina.Id });
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, DisciplinaDTO dto)
        {
            await _service.Atualizar(id, dto);
            return Ok(new { mensagem = "Disciplina atualizada com sucesso" });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Remover(id);
            return Ok(new { mensagem = "Disciplina removida com sucesso" });
        }
    }
}
