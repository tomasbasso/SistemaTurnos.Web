using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Application.DTOs.Common;

namespace SistemaTurnos.Web.Services
{
    public interface IUsuarioService
    {
        Task<PagedResultDto<PersonaDto>> GetUsuariosAsync(string? busqueda, int page = 1, int pageSize = 10, string? token = null);
        Task<PersonaDto?> GetByIdAsync(int id, string? token = null);
        Task UpdateAsync(int id, PersonaUpdateDto dto, string? token = null);
    }
}
