using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Services
{
    public class HistorialService : IHistorialService
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly ILogger<HistorialService> _logger;

        public HistorialService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, ILogger<HistorialService> logger)
        {
            _client = httpClientFactory.CreateClient("TurnosApi");
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public async Task<NotaClinicaDto?> CrearNotaAsync(NotaClinicaCreateDto dto, string? token = null)
        {
            SetToken(token);
            
            using var content = new MultipartFormDataContent();
            
            content.Add(new StringContent(dto.TurnoId.ToString()), nameof(dto.TurnoId));
            content.Add(new StringContent(dto.Contenido ?? ""), nameof(dto.Contenido));
            content.Add(new StringContent(dto.VisibleParaPaciente.ToString()), nameof(dto.VisibleParaPaciente));

            if (dto.Archivos != null)
            {
                foreach (var file in dto.Archivos)
                {
                    var fileContent = new StreamContent(file.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                    content.Add(fileContent, "Archivos", file.FileName);
                }
            }

            // The API expects the files in "Archivos" and the rest as form fields.
            var response = await _client.PostAsync($"api/historial/turnos/{dto.TurnoId}", content);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<NotaClinicaDto>(_jsonOptions);
            }
            
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError($"Error uploading note: {response.StatusCode} - {error}");
            throw new Exception($"Error al crear nota: {response.ReasonPhrase}. Detalles: {error}");
        }

        public async Task<IEnumerable<NotaClinicaDto>> GetByTurnoIdAsync(int turnoId, string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync($"api/historial/turnos/{turnoId}");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<IEnumerable<NotaClinicaDto>>(_jsonOptions);
                return result ?? new List<NotaClinicaDto>();
            }
            
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError($"Error getting notes for turn {turnoId}: {response.StatusCode} - {error}");
            return new List<NotaClinicaDto>();
        }

        public async Task<IEnumerable<NotaClinicaDto>> GetByPersonaIdAsync(int personaId, string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync($"api/historial/pacientes/{personaId}");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<IEnumerable<NotaClinicaDto>>(_jsonOptions);
                return result ?? new List<NotaClinicaDto>();
            }

            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError($"Error getting history for person {personaId}: {response.StatusCode} - {error}");
            // Throw so controller knows
            throw new Exception($"No se pudo obtener el historial: {response.StatusCode} - {error}");
        }

        private void SetToken(string? token)
        {
            if (string.IsNullOrEmpty(token))
            {
                var context = _httpContextAccessor.HttpContext;
                if (context?.User?.Identity?.IsAuthenticated == true)
                {
                    var claim = context.User.FindFirst("AccessToken");
                    if (claim != null) token = claim.Value;
                }
            }

             if(!string.IsNullOrEmpty(token))
                 _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
