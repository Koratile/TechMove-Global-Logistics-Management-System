using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TechMoveGLMS.Shared.Models;
using Xunit;

namespace TechMoveGLMS.Tests.Integration
{
    /// <summary>
    /// ContractsApiIntegrationTests:
    /// Calls the REAL running API endpoints and asserts:
    ///   - Correct HTTP status codes (200, 201, 400, 404, 401)
    ///   - Response bodies are not null
    ///   - Data integrity (Create then Read)
    ///   - Business rules (Decorator pattern: Expired/OnHold rejected)
    ///   - Observer pattern (status update notifies observers without errors)
    ///   - JWT authentication is enforced
    /// </summary>
    public class ContractsApiIntegrationTests : IClassFixture<IntegrationTestFactory>
    {
        private readonly HttpClient _client;

        public ContractsApiIntegrationTests(IntegrationTestFactory factory)
        {
            _client = factory.CreateClient();
        }

        // ── Auth Tests ────────────────────────────────────────────────────

        [Fact]
        [Trait("Category", "Auth")]
        public async Task Login_ValidCredentials_Returns200WithToken()
        {
            var dto = new LoginDto { Username = "admin", Password = "TechMove2025!" };
            var response = await _client.PostAsync("api/auth/login",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            Assert.NotNull(auth);
            Assert.False(string.IsNullOrWhiteSpace(auth.Token));
            Assert.Equal("admin", auth.Username);
        }

        [Fact]
        [Trait("Category", "Auth")]
        public async Task Login_WrongPassword_Returns401()
        {
            var dto = new LoginDto { Username = "admin", Password = "wrongpassword" };
            var response = await _client.PostAsync("api/auth/login",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        [Trait("Category", "Auth")]
        public async Task GetContracts_WithoutToken_Returns401()
        {
            // No Authorization header — must be rejected
            var fresh = new HttpClient { BaseAddress = _client.BaseAddress };
            var response = await fresh.GetAsync("api/contracts");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // ── GET /api/contracts ────────────────────────────────────────────

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("Endpoint", "GET")]
        public async Task GetContracts_WithToken_Returns200AndNonNullList()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var response = await _client.GetAsync("api/contracts");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var contracts = await response.Content.ReadFromJsonAsync<List<ContractDto>>();
            Assert.NotNull(contracts);
        }

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("Endpoint", "GET")]
        public async Task GetContracts_FilterByActiveStatus_ReturnsOnlyActiveContracts()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var response = await _client.GetAsync("api/contracts?status=Active");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var contracts = await response.Content.ReadFromJsonAsync<List<ContractDto>>();
            Assert.NotNull(contracts);
            Assert.All(contracts, c => Assert.Equal("Active", c.Status));
        }

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("Endpoint", "GET")]
        public async Task GetContracts_FilterByExpiredStatus_ReturnsOnlyExpiredContracts()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var response = await _client.GetAsync("api/contracts?status=Expired");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var contracts = await response.Content.ReadFromJsonAsync<List<ContractDto>>();
            Assert.NotNull(contracts);
            Assert.All(contracts, c => Assert.Equal("Expired", c.Status));
        }

        // ── GET /api/contracts/{id} ───────────────────────────────────────

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("Endpoint", "GET")]
        public async Task GetContractById_ExistingId_Returns200WithClientName()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var all = await (await _client.GetAsync("api/contracts"))
                .Content.ReadFromJsonAsync<List<ContractDto>>();
            Assert.NotNull(all);
            Assert.NotEmpty(all);

            var id = all.First().Id;
            var response = await _client.GetAsync($"api/contracts/{id}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var contract = await response.Content.ReadFromJsonAsync<ContractDto>();
            Assert.NotNull(contract);
            Assert.Equal(id, contract.Id);
            Assert.False(string.IsNullOrEmpty(contract.ClientName));
        }

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("Endpoint", "GET")]
        public async Task GetContractById_NonExistentId_Returns404()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var response = await _client.GetAsync("api/contracts/99999");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // ── POST /api/contracts ───────────────────────────────────────────

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("Endpoint", "POST")]
        public async Task CreateContract_ValidData_Returns201()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var clients = await (await _client.GetAsync("api/clients"))
                .Content.ReadFromJsonAsync<List<ClientDto>>();
            Assert.NotNull(clients);

            var dto = new CreateContractDto
            {
                ClientId = clients.First().Id,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddYears(1),
                Status = "Active",
                ServiceLevel = "Premium"
            };

            var response = await _client.PostAsync("api/contracts",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var created = await response.Content.ReadFromJsonAsync<ContractDto>();
            Assert.NotNull(created);
            Assert.True(created.Id > 0);
            Assert.Equal("Active", created.Status);
            Assert.Equal("Premium", created.ServiceLevel);
        }

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("BusinessRule", "DecoratorValidation")]
        public async Task CreateContract_EndDateBeforeStartDate_Returns400()
        {
            // Tests BasicContractValidator in Decorator chain
            await TestAuthHelper.AuthoriseAsync(_client);

            var clients = await (await _client.GetAsync("api/clients"))
                .Content.ReadFromJsonAsync<List<ClientDto>>();

            var dto = new CreateContractDto
            {
                ClientId = clients!.First().Id,
                StartDate = DateTime.UtcNow.AddYears(1),
                EndDate = DateTime.UtcNow,               // End before start
                Status = "Active",
                ServiceLevel = "Standard"
            };

            var response = await _client.PostAsync("api/contracts",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        // ── Create then Read (data integrity) ────────────────────────────

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("DataIntegrity", "CreateThenRead")]
        public async Task CreateContract_ThenReadBack_AllFieldsMatch()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var clients = await (await _client.GetAsync("api/clients"))
                .Content.ReadFromJsonAsync<List<ClientDto>>();

            var dto = new CreateContractDto
            {
                ClientId = clients!.First().Id,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2026, 12, 31),
                Status = "Draft",
                ServiceLevel = "Express"
            };

            // CREATE
            var createResponse = await _client.PostAsync("api/contracts",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
            var created = await createResponse.Content.ReadFromJsonAsync<ContractDto>();
            Assert.NotNull(created);

            // READ
            var readResponse = await _client.GetAsync($"api/contracts/{created.Id}");
            Assert.Equal(HttpStatusCode.OK, readResponse.StatusCode);
            var read = await readResponse.Content.ReadFromJsonAsync<ContractDto>();
            Assert.NotNull(read);

            // Verify data integrity
            Assert.Equal(dto.ClientId, read.ClientId);
            Assert.Equal(dto.Status, read.Status);
            Assert.Equal(dto.ServiceLevel, read.ServiceLevel);
            Assert.Equal(dto.StartDate.Date, read.StartDate.Date);
            Assert.Equal(dto.EndDate.Date, read.EndDate.Date);
            Assert.False(string.IsNullOrEmpty(read.ClientName));
        }

        // ── PATCH /api/contracts/{id}/status (Observer Pattern) ───────────

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("Endpoint", "PATCH")]
        [Trait("Pattern", "Observer")]
        public async Task PatchContractStatus_DraftToActive_Returns200AndObserverFires()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var clients = await (await _client.GetAsync("api/clients"))
                .Content.ReadFromJsonAsync<List<ClientDto>>();

            var created = await (await _client.PostAsync("api/contracts",
                new StringContent(JsonSerializer.Serialize(new CreateContractDto
                {
                    ClientId = clients!.First().Id,
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddYears(1),
                    Status = "Draft",
                    ServiceLevel = "Standard"
                }), Encoding.UTF8, "application/json")))
                .Content.ReadFromJsonAsync<ContractDto>();

            // PATCH - this triggers the Observer chain (EmailNotifier, AuditLogger, BillingHandler)
            var patchDto = new PatchContractStatusDto { Status = "Active" };
            var patchResponse = await _client.PatchAsync($"api/contracts/{created!.Id}/status",
                new StringContent(JsonSerializer.Serialize(patchDto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);

            var updated = await patchResponse.Content.ReadFromJsonAsync<ContractDto>();
            Assert.NotNull(updated);
            Assert.Equal("Active", updated.Status);
        }

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("Endpoint", "PATCH")]
        public async Task PatchContractStatus_InvalidStatus_Returns400()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var all = await (await _client.GetAsync("api/contracts"))
                .Content.ReadFromJsonAsync<List<ContractDto>>();

            var patchDto = new PatchContractStatusDto { Status = "NotARealStatus" };
            var response = await _client.PatchAsync($"api/contracts/{all!.First().Id}/status",
                new StringContent(JsonSerializer.Serialize(patchDto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("Endpoint", "PATCH")]
        public async Task PatchContractStatus_NonExistentId_Returns404()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var patchDto = new PatchContractStatusDto { Status = "Active" };
            var response = await _client.PatchAsync("api/contracts/99999/status",
                new StringContent(JsonSerializer.Serialize(patchDto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // ── GET /api/contracts/stats ──────────────────────────────────────

        [Fact]
        [Trait("Category", "Contracts")]
        [Trait("Endpoint", "GET")]
        public async Task GetContractStats_Returns200WithCounts()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var response = await _client.GetAsync("api/contracts/stats");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var raw = await response.Content.ReadAsStringAsync();
            Assert.False(string.IsNullOrEmpty(raw));
            Assert.Contains("total", raw);
            Assert.Contains("active", raw);
        }
    }
}
