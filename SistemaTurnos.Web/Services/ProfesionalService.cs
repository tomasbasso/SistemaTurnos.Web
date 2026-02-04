using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Application.DTOs.Common;

namespace SistemaTurnos.Web.Services
{
    public class ProfesionalService : IProfesionalService
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonOptions;

        public ProfesionalService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient("TurnosApi");
            _httpContextAccessor = httpContextAccessor;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() },
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };
        }

        public async Task<PagedResultDto<ProfesionalDto>> GetPagedAsync(string? busqueda, int page = 1, int pageSize = 10, string? sortBy = "nombre", string? sortDir = "asc", string? token = null)
        {
            SetToken(token);
            var query = System.Web.HttpUtility.ParseQueryString(string.Empty);
            if (!string.IsNullOrEmpty(busqueda)) query["busqueda"] = busqueda;
            query["page"] = page.ToString();
            query["pageSize"] = pageSize.ToString();
            query["sortBy"] = sortBy;
            query["sortDir"] = sortDir;

            var response = await _client.GetAsync($"api/profesionales?{query}");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PagedResultDto<ProfesionalDto>>(_jsonOptions);
                return result ?? new PagedResultDto<ProfesionalDto>();
            }
            return new PagedResultDto<ProfesionalDto>();
        }

        public async Task<IEnumerable<ServicioDto>> GetServiciosAsync(int profesionalId, string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync($"api/profesionales/{profesionalId}/servicios");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<IEnumerable<ServicioDto>>(_jsonOptions);
                return result ?? new List<ServicioDto>();
            }
            return new List<ServicioDto>();
        }

        public async Task AsignarServicioAsync(int profesionalId, int servicioId, string? token = null)
        {
            SetToken(token);
            await _client.PostAsync($"api/profesionales/{profesionalId}/servicios/{servicioId}", null);
        }

        public async Task RemoverServicioAsync(int profesionalId, int servicioId, string? token = null)
        {
            SetToken(token);
            await _client.DeleteAsync($"api/profesionales/{profesionalId}/servicios/{servicioId}");
        }

        public async Task ActualizarPerfilAsync(int profesionalId, ProfesionalPerfilUpdateDto dto, string? token = null)
        {
            SetToken(token);
            var response = await _client.PutAsJsonAsync($"api/profesionales/{profesionalId}/perfil", dto, _jsonOptions);
            response.EnsureSuccessStatusCode();
        }

        public async Task<string?> SubirFotoAsync(int profesionalId, IFormFile file, string? token = null)
        {
            SetToken(token);
            using var content = new MultipartFormDataContent();
            using var stream = file.OpenReadStream();
            using var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            content.Add(fileContent, "file", file.FileName);

            var response = await _client.PostAsync($"api/profesionales/{profesionalId}/foto", content);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            return result.GetProperty("url").GetString();
        }

        public async Task<ProfesionalDto?> GetByIdAsync(int id, string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync($"api/profesionales/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ProfesionalDto>(_jsonOptions);
            }
            return null;
        }

        public async Task<ProfesionalDto> CrearAsync(ProfesionalCreateDto dto, string? token = null)
        {
            SetToken(token);
            var response = await _client.PostAsJsonAsync("api/profesionales", dto, _jsonOptions);
            if (response.IsSuccessStatusCode)
            {
                 return await response.Content.ReadFromJsonAsync<ProfesionalDto>(_jsonOptions) 
                        ?? throw new ApplicationException("Error al deserializar respuesta.");
            }
            // Handle error, maybe read body
            throw new HttpRequestException($"Error al crear profesional: {response.StatusCode}");
        }

        public async Task EliminarAsync(int id, string? token = null)
        {
            SetToken(token);
            var response = await _client.DeleteAsync($"api/profesionales/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task ReactivarAsync(int id, string? token = null)
        {
            SetToken(token);
            var response = await _client.PutAsync($"api/profesionales/reactivar/{id}", null);
            response.EnsureSuccessStatusCode();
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
