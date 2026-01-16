using SistemaTurnos.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaTurnos.Web.Services
{
    public interface IPersonaService
    {
        Task<IEnumerable<PersonaDto>> GetPacientesByProfesionalAsync(int profesionalId);
        Task<PersonaDto> GetByIdAsync(int id);
    }
}
