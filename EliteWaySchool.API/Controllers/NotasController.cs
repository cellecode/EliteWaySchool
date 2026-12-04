using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EliteWaySchool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]   // lançar/alterar nota exige login
    public class NotasController : ControllerBase
    {
        private readonly INotaService _service;

        public NotasController(INotaService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Post(NotaDTO dto)
        {
            var nota = await _service.Lancar(dto);
            return Ok(new { mensagem = "Nota lançada com sucesso", id = nota.Id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, NotaDTO dto)
        {
            await _service.Atualizar(id, dto);
            return Ok(new { mensagem = "Nota atualizada com sucesso" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Remover(id);
            return Ok(new { mensagem = "Nota removida com sucesso" });
        }
    }
}
