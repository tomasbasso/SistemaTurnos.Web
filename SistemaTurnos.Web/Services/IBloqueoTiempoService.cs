using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Services
{
    public interface IBloqueoTiempoService
    {
        Task<IEnumerable<BloqueoTiempoDto>> GetByProfesionalIdAsync(int profesionalId, DateTime? desde = null, DateTime? hasta = null, string? token = null);
        Task<(BloqueoTiempoDto? Result, string? Error)> CreateAsync(int profesionalId, BloqueoTiempoCreateDto dto, string? token = null);
        Task DeleteAsync(int id, string? token = null);
    }
}
