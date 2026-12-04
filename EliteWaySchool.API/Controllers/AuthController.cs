using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EliteWaySchool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] LoginDTO dto)
        {
            await _authService.Registrar(dto);
            return Ok(new { mensagem = "Usuário registrado com sucesso." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var token = await _authService.Login(dto);
            return Ok(new { token, usuario = dto.Usuario });
        }
    }
}
