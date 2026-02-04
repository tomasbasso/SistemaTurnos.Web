using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Application.DTOs.Common;

namespace SistemaTurnos.Web.Services
{
    public class UsuarioService : IUsuarioService
    {
         private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonOptions;

        public UsuarioService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient("TurnosApi");
            _httpContextAccessor = httpContextAccessor;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public async Task<PagedResultDto<PersonaDto>> GetUsuariosAsync(string? busqueda, int page = 1, int pageSize = 10, string? token = null)
        {
            SetToken(token);
            var query = System.Web.HttpUtility.ParseQueryString(string.Empty);
            if (!string.IsNullOrEmpty(busqueda)) query["busqueda"] = busqueda;
            query["page"] = page.ToString();
            query["pageSize"] = pageSize.ToString();

            // Llama al endpoint de Personas (que requiere Admin)
            var response = await _client.GetAsync($"api/personas?{query}");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PagedResultDto<PersonaDto>>(_jsonOptions);
                return result ?? new PagedResultDto<PersonaDto>();
            }
            return new PagedResultDto<PersonaDto>();
        }

        public async Task<PersonaDto?> GetByIdAsync(int id, string? token = null)
        {
             SetToken(token);
             var response = await _client.GetAsync($"api/personas/{id}");
             if (response.IsSuccessStatusCode)
             {
                 return await response.Content.ReadFromJsonAsync<PersonaDto>(_jsonOptions);
             }
             return null;
        }

        public async Task UpdateAsync(int id, PersonaUpdateDto dto, string? token = null)
        {
            SetToken(token);
            await _client.PutAsJsonAsync($"api/personas/{id}", dto);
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
