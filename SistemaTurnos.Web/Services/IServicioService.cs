using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Services
{
    public interface IServicioService
    {
        Task<IEnumerable<ServicioDto>> GetAllAsync(string? token = null);
        Task<ServicioDto> CrearAsync(ServicioCreateDto dto, string? token = null);
        Task ActualizarAsync(int id, ServicioUpdateDto dto, string? token = null);
        Task EliminarAsync(int id, string? token = null);
    }
}
