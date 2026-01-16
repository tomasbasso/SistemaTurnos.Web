using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Services
{
    public interface IHorarioService
    {
        Task<IEnumerable<HorarioTrabajoDto>> GetByProfesionalIdAsync(int profesionalId, string? token = null);
        Task<(HorarioTrabajoDto? Result, string? Error)> CreateAsync(int profesionalId, HorarioTrabajoCreateDto dto, string? token = null);
        Task UpdateAsync(int id, HorarioTrabajoCreateDto dto, string? token = null);
        Task DeleteAsync(int id, string? token = null);
    }
}
