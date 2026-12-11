using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TechMoveGLMS.Shared.Models;
using Xunit;

namespace TechMoveGLMS.Tests.Integration
{
    /// <summary>
    /// ServiceRequestsApiIntegrationTests:
    /// Verifies the full pipeline:
    ///   Decorator validation → CurrencyService (stub) → Factory (Standard/Express)
    /// Also verifies that expired and on-hold contracts correctly block requests.
    /// </summary>
    public class ServiceRequestsApiIntegrationTests : IClassFixture<IntegrationTestFactory>
    {
        private readonly HttpClient _client;

        public ServiceRequestsApiIntegrationTests(IntegrationTestFactory factory)
        {
            _client = factory.CreateClient();
        }

        // ── GET /api/servicerequests ──────────────────────────────────────

        [Fact]
        [Trait("Category", "ServiceRequests")]
        public async Task GetServiceRequests_Returns200AndNonNullList()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var response = await _client.GetAsync("api/servicerequests");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var requests = await response.Content.ReadFromJsonAsync<List<ServiceRequestDto>>();
            Assert.NotNull(requests);
        }

        // ── POST /api/servicerequests (Active contract — should succeed) ──

        [Fact]
        [Trait("Category", "ServiceRequests")]
        [Trait("BusinessRule", "ActiveContract")]
        [Trait("Pattern", "Factory+Decorator+Currency")]
        public async Task CreateServiceRequest_OnActiveContract_Returns201WithZARCalculated()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var activeContracts = await (await _client.GetAsync("api/contracts?status=Active"))
                .Content.ReadFromJsonAsync<List<ContractDto>>();
            Assert.NotNull(activeContracts);
            Assert.NotEmpty(activeContracts);

            var dto = new CreateServiceRequestDto
            {
                ContractId = activeContracts.First().Id,
                Description = "Shipment from JHB to CPT",
                USDAmount = 1000m,
                ServiceLevel = "standard"
            };

            var response = await _client.PostAsync("api/servicerequests",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var created = await response.Content.ReadFromJsonAsync<ServiceRequestDto>();
            Assert.NotNull(created);
            Assert.True(created.Id > 0);
            Assert.Equal(1000m, created.USDAmount);
            // ZAR = 1000 * 18.50 (stub rate) = 18500
            Assert.Equal(18500m, created.ZARAmount);
            Assert.Equal(18.50m, created.ExchangeRateUsed);
            Assert.Equal("Pending", created.Status);
            // Factory should have prepended [Standard]
            Assert.Contains("[Standard]", created.Description);
        }

        [Fact]
        [Trait("Category", "ServiceRequests")]
        [Trait("Pattern", "Factory")]
        public async Task CreateServiceRequest_ExpressLevel_DescriptionHasExpressPrefix()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var activeContracts = await (await _client.GetAsync("api/contracts?status=Active"))
                .Content.ReadFromJsonAsync<List<ContractDto>>();

            var dto = new CreateServiceRequestDto
            {
                ContractId = activeContracts!.First().Id,
                Description = "Urgent cargo",
                USDAmount = 500m,
                ServiceLevel = "express"  // Express factory
            };

            var response = await _client.PostAsync("api/servicerequests",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var created = await response.Content.ReadFromJsonAsync<ServiceRequestDto>();
            Assert.NotNull(created);
            // ExpressRequestFactory prepends [EXPRESS]
            Assert.Contains("[EXPRESS]", created.Description);
        }

        // ── POST on Expired contract (Decorator blocks it) ───────────────

        [Fact]
        [Trait("Category", "ServiceRequests")]
        [Trait("BusinessRule", "ExpiredContractBlocked")]
        [Trait("Pattern", "Decorator")]
        public async Task CreateServiceRequest_OnExpiredContract_Returns400()
        {
            // StatusValidatorDecorator in chain must reject this
            await TestAuthHelper.AuthoriseAsync(_client);

            var expiredContracts = await (await _client.GetAsync("api/contracts?status=Expired"))
                .Content.ReadFromJsonAsync<List<ContractDto>>();
            Assert.NotNull(expiredContracts);
            Assert.NotEmpty(expiredContracts);

            var dto = new CreateServiceRequestDto
            {
                ContractId = expiredContracts.First().Id,
                Description = "Should be blocked by Decorator",
                USDAmount = 200m,
                ServiceLevel = "standard"
            };

            var response = await _client.PostAsync("api/servicerequests",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        [Trait("Category", "ServiceRequests")]
        [Trait("BusinessRule", "OnHoldContractBlocked")]
        [Trait("Pattern", "Decorator")]
        public async Task CreateServiceRequest_OnOnHoldContract_Returns400()
        {
            // StatusValidatorDecorator in chain must reject this
            await TestAuthHelper.AuthoriseAsync(_client);

            var onHoldContracts = await (await _client.GetAsync("api/contracts?status=OnHold"))
                .Content.ReadFromJsonAsync<List<ContractDto>>();
            Assert.NotNull(onHoldContracts);
            Assert.NotEmpty(onHoldContracts);

            var dto = new CreateServiceRequestDto
            {
                ContractId = onHoldContracts.First().Id,
                Description = "Should be blocked",
                USDAmount = 100m,
                ServiceLevel = "standard"
            };

            var response = await _client.PostAsync("api/servicerequests",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        [Trait("Category", "ServiceRequests")]
        [Trait("BusinessRule", "ContractNotFound")]
        public async Task CreateServiceRequest_ContractNotFound_Returns404()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var dto = new CreateServiceRequestDto
            {
                ContractId = 99999,
                Description = "Non-existent contract",
                USDAmount = 100m,
                ServiceLevel = "standard"
            };

            var response = await _client.PostAsync("api/servicerequests",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // ── Create then Read (data integrity) ────────────────────────────

        [Fact]
        [Trait("Category", "ServiceRequests")]
        [Trait("DataIntegrity", "CreateThenRead")]
        public async Task CreateServiceRequest_ThenReadBack_AllFieldsMatch()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var activeContracts = await (await _client.GetAsync("api/contracts?status=Active"))
                .Content.ReadFromJsonAsync<List<ContractDto>>();

            var dto = new CreateServiceRequestDto
            {
                ContractId = activeContracts!.First().Id,
                Description = "Data integrity test shipment",
                USDAmount = 750m,
                ServiceLevel = "standard"
            };

            // CREATE
            var createResponse = await _client.PostAsync("api/servicerequests",
                new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
            var created = await createResponse.Content.ReadFromJsonAsync<ServiceRequestDto>();
            Assert.NotNull(created);

            // READ
            var readResponse = await _client.GetAsync($"api/servicerequests/{created.Id}");
            Assert.Equal(HttpStatusCode.OK, readResponse.StatusCode);
            var read = await readResponse.Content.ReadFromJsonAsync<ServiceRequestDto>();
            Assert.NotNull(read);

            // Verify data integrity
            Assert.Equal(dto.ContractId, read.ContractId);
            Assert.Equal(750m, read.USDAmount);
            Assert.Equal(750m * 18.50m, read.ZARAmount);  // Stub rate = 18.50
            Assert.Equal(18.50m, read.ExchangeRateUsed);
            Assert.Equal("Pending", read.Status);
        }

        // ── PATCH /api/servicerequests/{id}/status ────────────────────────

        [Fact]
        [Trait("Category", "ServiceRequests")]
        [Trait("Endpoint", "PATCH")]
        public async Task UpdateServiceRequestStatus_PendingToApproved_Returns200()
        {
            await TestAuthHelper.AuthoriseAsync(_client);

            var requests = await (await _client.GetAsync("api/servicerequests"))
                .Content.ReadFromJsonAsync<List<ServiceRequestDto>>();
            Assert.NotNull(requests);
            Assert.NotEmpty(requests);

            var id = requests.First(r => r.Status == "Pending").Id;
            var patchDto = new PatchContractStatusDto { Status = "Approved" };

            var response = await _client.PatchAsync($"api/servicerequests/{id}/status",
                new StringContent(JsonSerializer.Serialize(patchDto), Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var updated = await response.Content.ReadFromJsonAsync<ServiceRequestDto>();
            Assert.NotNull(updated);
            Assert.Equal("Approved", updated.Status);
        }
    }
}
