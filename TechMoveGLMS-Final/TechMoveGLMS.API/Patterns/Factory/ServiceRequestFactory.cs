using TechMoveGLMS.API.Models;

namespace TechMoveGLMS.API.Patterns.Factory
{
    // ── Factory Pattern (Service Requests) ────────────────────────────────
    // Moved from MVC layer into the API layer.
    // The API's ServiceRequest repository uses this to create requests.

    public interface IServiceRequestFactory
    {
        // Creates a service request with appropriate defaults for the request type
        ServiceRequest CreateRequest(Contract contract, string description,
            decimal usdAmount, decimal exchangeRate);
    }

    // Concrete Factory for Standard service requests
    public class StandardRequestFactory : IServiceRequestFactory
    {
        public ServiceRequest CreateRequest(Contract contract, string description,
            decimal usdAmount, decimal exchangeRate)
        {
            return new ServiceRequest
            {
                ContractId = contract.Id,
                Description = $"[Standard] {description}",
                USDAmount = usdAmount,
                ZARAmount = usdAmount * exchangeRate,
                ExchangeRateUsed = exchangeRate,
                Status = "Pending",
                RequestDate = DateTime.UtcNow
            };
        }
    }

    // Concrete Factory for Express service requests
    public class ExpressRequestFactory : IServiceRequestFactory
    {
        public ServiceRequest CreateRequest(Contract contract, string description,
            decimal usdAmount, decimal exchangeRate)
        {
            return new ServiceRequest
            {
                ContractId = contract.Id,
                Description = $"[EXPRESS] {description}",
                USDAmount = usdAmount,
                ZARAmount = usdAmount * exchangeRate,
                ExchangeRateUsed = exchangeRate,
                Status = "Pending",
                RequestDate = DateTime.UtcNow
            };
        }
    }

    // Factory Provider - decides which concrete factory to use based on service level
    public static class ServiceRequestFactoryProvider
    {
        public static IServiceRequestFactory GetFactory(string? serviceLevel)
        {
            return serviceLevel?.ToLower() switch
            {
                "express" => new ExpressRequestFactory(),
                _ => new StandardRequestFactory()
            };
        }
    }
}
