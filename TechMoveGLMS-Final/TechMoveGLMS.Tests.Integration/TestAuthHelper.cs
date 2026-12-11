using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TechMoveGLMS.Shared.Models;

namespace TechMoveGLMS.Tests.Integration
{
    public static class TestAuthHelper
    {
        public static async Task<string> GetTokenAsync(HttpClient client)
        {
            var loginDto = new LoginDto { Username = "admin", Password = "TechMove2025!" };
            var response = await client.PostAsync("api/auth/login",
                new StringContent(JsonSerializer.Serialize(loginDto), Encoding.UTF8, "application/json"));

            response.EnsureSuccessStatusCode();
            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            return auth?.Token ?? throw new Exception("No token returned from auth endpoint.");
        }

        public static void SetBearer(HttpClient client, string token)
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public static async Task AuthoriseAsync(HttpClient client)
        {
            var token = await GetTokenAsync(client);
            SetBearer(client, token);
        }
    }
}
