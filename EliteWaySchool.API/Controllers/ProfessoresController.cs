using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EliteWaySchool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessoresController : ControllerBase
    {
        private readonly IProfessorService _service;

        public ProfessoresController(IProfessorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ListarTodos());

        // GET api/Professores/2/turmas -> relação Professor 1:N Turmas
        [HttpGet("{id}/turmas")]
        public async Task<IActionResult> GetComTurmas(int id) => Ok(await _service.BuscarComTurmas(id));

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post(ProfessorDTO dto)
        {
            var professor = await _service.Criar(dto);
            return Ok(new { mensagem = "Professor cadastrado com sucesso", id = professor.Id });
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, ProfessorDTO dto)
        {
            await _service.Atualizar(id, dto);
            return Ok(new { mensagem = "Professor atualizado com sucesso" });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Remover(id);
            return Ok(new { mensagem = "Professor removido com sucesso" });
        }
    }
}
