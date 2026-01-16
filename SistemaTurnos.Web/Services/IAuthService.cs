using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
        Task<bool> RegisterAsync(PersonaCreateDto dto);
    }
}
