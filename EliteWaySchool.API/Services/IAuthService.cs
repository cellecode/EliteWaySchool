using EliteWaySchool.API.DTOs;

namespace EliteWaySchool.API.Services
{
    public interface IAuthService
    {
        Task Registrar(LoginDTO dto);
        Task<string> Login(LoginDTO dto);
    }
}
