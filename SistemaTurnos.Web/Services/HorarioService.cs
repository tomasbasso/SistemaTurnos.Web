using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Headers;
using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Services
{
    public class HorarioService : IHorarioService
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonOptions;

        public HorarioService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient("TurnosApi");
            _httpContextAccessor = httpContextAccessor;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public async Task<IEnumerable<HorarioTrabajoDto>> GetByProfesionalIdAsync(int profesionalId, string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync($"api/profesionales/{profesionalId}/horarios");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<IEnumerable<HorarioTrabajoDto>>(_jsonOptions);
                return result ?? new List<HorarioTrabajoDto>();
            }
            return new List<HorarioTrabajoDto>();
        }

        public async Task<(HorarioTrabajoDto? Result, string? Error)> CreateAsync(int profesionalId, HorarioTrabajoCreateDto dto, string? token = null)
        {
            SetToken(token);
            var response = await _client.PostAsJsonAsync($"api/profesionales/{profesionalId}/horarios", dto, _jsonOptions);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<HorarioTrabajoDto>(_jsonOptions);
                return (result, null);
            }
            else 
            {
               var errorContent = await response.Content.ReadAsStringAsync();
               return (null, $"Error {response.StatusCode}: {errorContent}");
            }
        }

        public async Task UpdateAsync(int id, HorarioTrabajoCreateDto dto, string? token = null)
        {
            SetToken(token);
            await _client.PutAsJsonAsync($"api/horarios/{id}", dto);
        }

        public async Task DeleteAsync(int id, string? token = null)
        {
            SetToken(token);
            await _client.DeleteAsync($"api/horarios/{id}");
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
