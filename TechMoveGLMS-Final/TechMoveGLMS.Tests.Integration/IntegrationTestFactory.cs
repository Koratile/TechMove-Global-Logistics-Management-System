using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TechMoveGLMS.API.Data;
using TechMoveGLMS.API.Models;
using TechMoveGLMS.API.Patterns.Observer;
using TechMoveGLMS.API.Services;

namespace TechMoveGLMS.Tests.Integration
{
    /// <summary>
    /// IntegrationTestFactory: Starts the REAL API application in memory.
    /// SQL Server is replaced with an in-memory EF Core database so tests
    /// run without Docker. All controllers, repositories, and design patterns
    /// (Decorator, Observer, Factory) execute as in production.
    /// </summary>
    public class IntegrationTestFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove real SQL Server registration
                var dbDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                if (dbDescriptor != null) services.Remove(dbDescriptor);

                // Remove real CurrencyService HttpClient (avoid real HTTP calls in tests)
                var httpDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(ICurrencyService));
                if (httpDescriptor != null) services.Remove(httpDescriptor);

                // Replace with in-memory DB — unique per test run
                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid()));

                // Replace CurrencyService with a stub returning a fixed rate
                services.AddScoped<ICurrencyService, StubCurrencyService>();

                // Build and seed
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.EnsureCreated();
                SeedTestData(db);
            });
        }

        private static void SeedTestData(ApplicationDbContext db)
        {
            if (db.Clients.Any()) return;

            var client1 = new Client
            {
                FirstName = "Khumo",
                LastName = "Machoga",
                Email = "khumo.machoga@glms.com",
                PhoneNumber = "+27 82 111 1111",
                Region = "Johannesburg"
            };
            var client2 = new Client
            {
                FirstName = "Test",
                LastName = "Client",
                Email = "test.client@glms.com",
                PhoneNumber = "+27 82 222 2222",
                Region = "Cape Town"
            };
            db.Clients.AddRange(client1, client2);
            db.SaveChanges();

            var activeContract = new Contract
            {
                ClientId = client1.Id,
                StartDate = DateTime.UtcNow.AddMonths(-3),
                EndDate = DateTime.UtcNow.AddMonths(9),
                Status = "Active",
                ServiceLevel = "Premium"
            };
            var expiredContract = new Contract
            {
                ClientId = client2.Id,
                StartDate = DateTime.UtcNow.AddYears(-2),
                EndDate = DateTime.UtcNow.AddDays(-30),
                Status = "Expired",
                ServiceLevel = "Standard"
            };
            var onHoldContract = new Contract
            {
                ClientId = client1.Id,
                StartDate = DateTime.UtcNow.AddMonths(-1),
                EndDate = DateTime.UtcNow.AddYears(1),
                Status = "OnHold",
                ServiceLevel = "Express"
            };
            db.Contracts.AddRange(activeContract, expiredContract, onHoldContract);
            db.SaveChanges();

            db.ServiceRequests.Add(new ServiceRequest
            {
                ContractId = activeContract.Id,
                Description = "[Premium] Seeded shipment request",
                USDAmount = 1000m,
                ZARAmount = 18500m,
                ExchangeRateUsed = 18.50m,
                RequestDate = DateTime.UtcNow.AddDays(-2),
                Status = "Pending"
            });
            db.SaveChanges();
        }
    }

    /// <summary>
    /// StubCurrencyService: Returns a fixed exchange rate in tests.
    /// Avoids real HTTP calls and ensures deterministic ZAR calculations.
    /// </summary>
    public class StubCurrencyService : ICurrencyService
    {
        public Task<decimal> GetUsdToZarRate() => Task.FromResult(18.50m);
    }
}
