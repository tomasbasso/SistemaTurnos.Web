using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Application.DTOs.Common;

namespace SistemaTurnos.Web.Services
{
    public interface IProfesionalService
    {
        Task<PagedResultDto<ProfesionalDto>> GetPagedAsync(string? busqueda, int page = 1, int pageSize = 10, string? sortBy = "nombre", string? sortDir = "asc", string? token = null);
        Task<IEnumerable<ServicioDto>> GetServiciosAsync(int profesionalId, string? token = null);
        Task AsignarServicioAsync(int profesionalId, int servicioId, string? token = null);
        Task RemoverServicioAsync(int profesionalId, int servicioId, string? token = null);
        Task ActualizarPerfilAsync(int profesionalId, ProfesionalPerfilUpdateDto dto, string? token = null);
        Task<string?> SubirFotoAsync(int profesionalId, IFormFile file, string? token = null);
        Task<ProfesionalDto?> GetByIdAsync(int id, string? token = null);
        Task<ProfesionalDto> CrearAsync(ProfesionalCreateDto dto, string? token = null);
        Task EliminarAsync(int id, string? token = null);
        Task ReactivarAsync(int id, string? token = null);
    }
}
