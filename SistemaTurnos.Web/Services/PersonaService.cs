using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SistemaTurnos.Application.DTOs;

using System.Text.Json.Serialization;

namespace SistemaTurnos.Web.Services
{
    public class PersonaService : IPersonaService
    {
        private readonly HttpClient _client;
        private readonly ILogger<PersonaService> _logger;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PersonaService(IHttpClientFactory httpClientFactory, ILogger<PersonaService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient("TurnosApi");
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _jsonOptions = new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public async Task<IEnumerable<PersonaDto>> GetPacientesByProfesionalAsync(int profesionalId)
        {
            SetToken();
            var response = await _client.GetAsync($"api/personas/profesional/{profesionalId}");
            
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error API ({response.StatusCode}): {error}");
            }

            var content = await response.Content.ReadAsStringAsync();
            try 
            {
                return JsonSerializer.Deserialize<IEnumerable<PersonaDto>>(content, _jsonOptions) ?? new List<PersonaDto>();
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error deserializando pacientes: {ex.Message}. Content: {content}");
            }
        }

        public async Task<PersonaDto> GetByIdAsync(int id)
        {
             try
            {
                SetToken();
                var response = await _client.GetAsync($"api/personas/{id}");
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

        private void SetToken()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context?.User?.Identity?.IsAuthenticated == true)
            {
                var claim = context.User.FindFirst("AccessToken");
                if (claim != null)
                {
                     _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", claim.Value);
                }
            }
        }
    }
}
