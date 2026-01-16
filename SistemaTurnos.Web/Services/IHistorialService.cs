using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Services
{
    public interface IHistorialService
    {
        Task<NotaClinicaDto?> CrearNotaAsync(NotaClinicaCreateDto dto, string? token = null);
        Task<IEnumerable<NotaClinicaDto>> GetByTurnoIdAsync(int turnoId, string? token = null);
        Task<IEnumerable<NotaClinicaDto>> GetByPersonaIdAsync(int personaId, string? token = null);
    }
}
