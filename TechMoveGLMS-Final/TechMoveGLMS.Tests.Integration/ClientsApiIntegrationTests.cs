using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TechMoveGLMS.Shared.Models;
using Xunit;

namespace TechMoveGLMS.Tests.Integration
{
    public class ClientsApiIntegrationTests : IClassFixture<IntegrationTestFactory>
    {
        private readonly HttpClient _client;

        public ClientsApiIntegrationTests(IntegrationTestFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        [Trait("Category", "Clients")]
        public async Task GetClients_Returns200AndNonEmptyList()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var response = await _client.GetAsync("api/clients");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var clients = await response.Content.ReadFromJsonAsync<List<ClientDto>>();
            Assert.NotNull(clients);
            Assert.NotEmpty(clients);
        }

        [Fact]
        [Trait("Category", "Clients")]
        [Trait("DataIntegrity", "CreateThenRead")]
        public async Task CreateClient_ThenReadBack_AllFieldsMatch()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var dto = new CreateClientDto
            {
                FirstName = "Integration",
                LastName = "Tester",
                Email = $"test.{Guid.NewGuid():N}@glms.com",
                PhoneNumber = "+27 83 999 8888",
                Region = "Pretoria"
            };

            // CREATE
            var createResponse = await _client.PostAsync("api/clients",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
            var created = await createResponse.Content.ReadFromJsonAsync<ClientDto>();
            Assert.NotNull(created);
            Assert.True(created.Id > 0);

            // READ
            var readResponse = await _client.GetAsync($"api/clients/{created.Id}");
            Assert.Equal(HttpStatusCode.OK, readResponse.StatusCode);
            var read = await readResponse.Content.ReadFromJsonAsync<ClientDto>();
            Assert.NotNull(read);

            Assert.Equal(dto.FirstName, read.FirstName);
            Assert.Equal(dto.LastName, read.LastName);
            Assert.Equal(dto.Email, read.Email);
            Assert.Equal(dto.PhoneNumber, read.PhoneNumber);
            Assert.Equal(dto.Region, read.Region);
        }

        [Fact]
        [Trait("Category", "Clients")]
        public async Task GetClientById_NonExistentId_Returns404()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var response = await _client.GetAsync("api/clients/99999");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        [Trait("Category", "Clients")]
        public async Task GetClientCount_Returns200WithNumber()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var response = await _client.GetAsync("api/clients/count");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var raw = await response.Content.ReadAsStringAsync();
            Assert.True(int.TryParse(raw, out var count));
            Assert.True(count >= 0);
        }
    }
}
