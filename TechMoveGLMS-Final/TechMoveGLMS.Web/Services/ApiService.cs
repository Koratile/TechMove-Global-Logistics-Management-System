using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TechMoveGLMS.Shared.Models;

namespace TechMoveGLMS.Web.Services
{
    /// <summary>
    /// ApiService: The ONLY way the MVC frontend talks to data.
    /// Zero EF Core. Zero SQL. All data comes via HttpClient → Web API.
    /// This is the "Service Layer" for the presentation tier.
    /// </summary>
    public class ApiService
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _accessor;
        private readonly ILogger<ApiService> _logger;

        private static readonly JsonSerializerOptions _jsonOpts = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public ApiService(HttpClient http, IHttpContextAccessor accessor, ILogger<ApiService> logger)
        {
            _http = http;
            _accessor = accessor;
            _logger = logger;
        }

        // ── Auth ──────────────────────────────────────────────────────────

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var response = await _http.PostAsync("api/auth/login",
                Serialize(dto));
            if (!response.IsSuccessStatusCode) return null;
            return await DeserializeAsync<AuthResponseDto>(response);
        }

        // ── Contracts ─────────────────────────────────────────────────────

        public async Task<List<ContractDto>> GetContractsAsync(
            DateTime? startDate = null, DateTime? endDate = null, string? status = null)
        {
            SetAuthHeader();
            var qs = BuildQuery(
                ("startDate", startDate?.ToString("yyyy-MM-dd")),
                ("endDate", endDate?.ToString("yyyy-MM-dd")),
                ("status", status));

            var response = await _http.GetAsync($"api/contracts{qs}");
            return await DeserializeAsync<List<ContractDto>>(response) ?? new();
        }

        public async Task<ContractDto?> GetContractAsync(int id)
        {
            SetAuthHeader();
            var response = await _http.GetAsync($"api/contracts/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            return await DeserializeAsync<ContractDto>(response);
        }

        public async Task<(ContractDto? contract, string? error)> CreateContractAsync(CreateContractDto dto)
        {
            SetAuthHeader();
            var response = await _http.PostAsync("api/contracts", Serialize(dto));
            if (response.IsSuccessStatusCode)
                return (await DeserializeAsync<ContractDto>(response), null);
            return (null, await ParseError(response));
        }

        public async Task<(ContractDto? contract, string? error)> UpdateContractStatusAsync(int id, string status)
        {
            SetAuthHeader();
            var response = await _http.PatchAsync($"api/contracts/{id}/status",
                Serialize(new PatchContractStatusDto { Status = status }));
            if (response.IsSuccessStatusCode)
                return (await DeserializeAsync<ContractDto>(response), null);
            return (null, await ParseError(response));
        }

        public async Task<string?> DeleteContractAsync(int id)
        {
            SetAuthHeader();
            var response = await _http.DeleteAsync($"api/contracts/{id}");
            if (response.IsSuccessStatusCode) return null;
            return await ParseError(response);
        }

        public async Task<object?> GetContractStatsAsync()
        {
            SetAuthHeader();
            var response = await _http.GetAsync("api/contracts/stats");
            return await DeserializeAsync<object>(response);
        }

        public async Task<List<ContractDto>> GetRecentContractsAsync(int count = 5)
        {
            SetAuthHeader();
            var response = await _http.GetAsync($"api/contracts/recent?count={count}");
            return await DeserializeAsync<List<ContractDto>>(response) ?? new();
        }

        public async Task<int> GetExpiringContractsCountAsync(int days = 30)
        {
            SetAuthHeader();
            var response = await _http.GetAsync($"api/contracts/expiring?days={days}");
            if (!response.IsSuccessStatusCode) return 0;
            var raw = await response.Content.ReadAsStringAsync();
            return int.TryParse(raw, out var n) ? n : 0;
        }

        // ── Clients ───────────────────────────────────────────────────────

        public async Task<List<ClientDto>> GetClientsAsync()
        {
            SetAuthHeader();
            var response = await _http.GetAsync("api/clients");
            return await DeserializeAsync<List<ClientDto>>(response) ?? new();
        }

        public async Task<ClientDto?> GetClientAsync(int id)
        {
            SetAuthHeader();
            var response = await _http.GetAsync($"api/clients/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            return await DeserializeAsync<ClientDto>(response);
        }

        public async Task<(ClientDto? client, string? error)> CreateClientAsync(CreateClientDto dto)
        {
            SetAuthHeader();
            var response = await _http.PostAsync("api/clients", Serialize(dto));
            if (response.IsSuccessStatusCode)
                return (await DeserializeAsync<ClientDto>(response), null);
            return (null, await ParseError(response));
        }

        public async Task<string?> DeleteClientAsync(int id)
        {
            SetAuthHeader();
            var response = await _http.DeleteAsync($"api/clients/{id}");
            if (response.IsSuccessStatusCode) return null;
            return await ParseError(response);
        }

        public async Task<int> GetClientCountAsync()
        {
            SetAuthHeader();
            var response = await _http.GetAsync("api/clients/count");
            if (!response.IsSuccessStatusCode) return 0;
            var raw = await response.Content.ReadAsStringAsync();
            return int.TryParse(raw, out var n) ? n : 0;
        }

        // ── Service Requests ──────────────────────────────────────────────

        public async Task<List<ServiceRequestDto>> GetServiceRequestsAsync()
        {
            SetAuthHeader();
            var response = await _http.GetAsync("api/servicerequests");
            return await DeserializeAsync<List<ServiceRequestDto>>(response) ?? new();
        }

        public async Task<ServiceRequestDto?> GetServiceRequestAsync(int id)
        {
            SetAuthHeader();
            var response = await _http.GetAsync($"api/servicerequests/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            return await DeserializeAsync<ServiceRequestDto>(response);
        }

        public async Task<(ServiceRequestDto? request, string? error)> CreateServiceRequestAsync(
            CreateServiceRequestDto dto)
        {
            SetAuthHeader();
            var response = await _http.PostAsync("api/servicerequests", Serialize(dto));
            if (response.IsSuccessStatusCode)
                return (await DeserializeAsync<ServiceRequestDto>(response), null);
            return (null, await ParseError(response));
        }

        public async Task<string?> UpdateServiceRequestStatusAsync(int id, string status)
        {
            SetAuthHeader();
            var response = await _http.PatchAsync($"api/servicerequests/{id}/status",
                Serialize(new PatchContractStatusDto { Status = status }));
            if (response.IsSuccessStatusCode) return null;
            return await ParseError(response);
        }

        public async Task<string?> DeleteServiceRequestAsync(int id)
        {
            SetAuthHeader();
            var response = await _http.DeleteAsync($"api/servicerequests/{id}");
            if (response.IsSuccessStatusCode) return null;
            return await ParseError(response);
        }

        public async Task<List<ServiceRequestDto>> GetRecentServiceRequestsAsync(int count = 5)
        {
            SetAuthHeader();
            var response = await _http.GetAsync($"api/servicerequests/recent?count={count}");
            return await DeserializeAsync<List<ServiceRequestDto>>(response) ?? new();
        }

        public async Task<int> GetServiceRequestCountAsync()
        {
            SetAuthHeader();
            var response = await _http.GetAsync("api/servicerequests/count");
            if (!response.IsSuccessStatusCode) return 0;
            var raw = await response.Content.ReadAsStringAsync();
            return int.TryParse(raw, out var n) ? n : 0;
        }

        // ── Helpers ───────────────────────────────────────────────────────

        private void SetAuthHeader()
        {
            var token = _accessor.HttpContext?.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
        }

        private static StringContent Serialize(object obj) =>
            new StringContent(JsonSerializer.Serialize(obj), Encoding.UTF8, "application/json");

        private static async Task<T?> DeserializeAsync<T>(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(content)) return default;
            return JsonSerializer.Deserialize<T>(content, _jsonOpts);
        }

        private static string BuildQuery(params (string key, string? value)[] pairs)
        {
            var parts = pairs
                .Where(p => !string.IsNullOrEmpty(p.value))
                .Select(p => $"{p.key}={Uri.EscapeDataString(p.value!)}");
            var qs = string.Join("&", parts);
            return qs.Length > 0 ? "?" + qs : string.Empty;
        }

        private static async Task<string> ParseError(HttpResponseMessage response)
        {
            var raw = await response.Content.ReadAsStringAsync();
            try
            {
                var doc = JsonDocument.Parse(raw);
                if (doc.RootElement.TryGetProperty("message", out var msg))
                    return msg.GetString() ?? raw;
            }
            catch { }
            return raw;
        }
    }
}
