using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EliteWaySchool.API.DTOs;
using EliteWaySchool.API.Models;
using EliteWaySchool.API.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace EliteWaySchool.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _repository;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<Usuario> _passwordHasher = new();

        public AuthService(IUsuarioRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        public async Task Registrar(LoginDTO dto)
        {
            if (await _repository.BuscarPorNome(dto.Usuario.Trim()) != null)
                throw new RegraNegocioException("Usuário já existe no sistema.");

            var novoUsuario = new Usuario { NomeUsuario = dto.Usuario.Trim() };
            novoUsuario.Senha = _passwordHasher.HashPassword(novoUsuario, dto.Senha);   // nunca salva a senha pura

            await _repository.Adicionar(novoUsuario);
        }

        public async Task<string> Login(LoginDTO dto)
        {
             var usuario = await _repository.BuscarPorNome(dto.Usuario.Trim())
                ?? throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

            var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, dto.Senha);
            if (resultado == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

            // ----- Geração do token JWT -----
            // Usa a MESMA chave, emissor e público configurados no Program.cs,
            // senão o token gerado aqui seria recusado na validação.
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]!);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, usuario.NomeUsuario)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
