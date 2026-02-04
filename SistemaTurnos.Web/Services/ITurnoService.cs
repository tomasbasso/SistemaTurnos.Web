using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Web.DTOs;

namespace SistemaTurnos.Web.Services
{
    public interface ITurnoService
    {
        Task<IEnumerable<TurnoDto>> GetAllAsync(string? token = null);
        Task<IEnumerable<TurnoDto>> GetAgendaGlobalAsync(DateTime? desde, DateTime? hasta, string? token = null);
        Task<IEnumerable<TurnoDto>> GetMisTurnosAsync(string? token = null);
        Task<TurnoDto?> GetByIdAsync(int id, string? token = null);
        Task<TurnoDto?> CrearAsync(TurnoCreateDto dto, string? token = null);
        Task<IEnumerable<SlotDto>> GetSlotsDisponiblesAsync(int profesionalId, int servicioId, DateTime fecha, string? token = null);
        Task CancelarAsync(int id, string? token = null);
        Task FinalizarAsync(int id, string? token = null);
        Task<IEnumerable<SistemaTurnos.Web.DTOs.AgendaTurnoDto>> ObtenerAgendaProfesionalAsync(int profesionalId, DateTime? desde, DateTime? hasta, string? token = null);
        Task<TurnoDto?> CrearSecretariaAsync(TurnoCreateBySecretariaDto dto, string? token = null);
    }
}
