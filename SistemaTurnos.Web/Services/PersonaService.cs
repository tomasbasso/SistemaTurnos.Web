using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Services
{
    public class PersonaService : IPersonaService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PersonaService> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        public PersonaService(HttpClient httpClient, ILogger<PersonaService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<IEnumerable<PersonaDto>> GetPacientesByProfesionalAsync(int profesionalId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/personas/profesional/{profesionalId}");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<IEnumerable<PersonaDto>>(content, _jsonOptions) ?? new List<PersonaDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error parsing patients for professional {profesionalId}");
                return new List<PersonaDto>();
            }
        }

        public async Task<PersonaDto> GetByIdAsync(int id)
        {
             try
            {
                var response = await _httpClient.GetAsync($"api/personas/{id}");
                if (!response.IsSuccessStatusCode) return null;

                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<PersonaDto>(content, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching person {id}");
                return null;
            }
        }
    }
}
