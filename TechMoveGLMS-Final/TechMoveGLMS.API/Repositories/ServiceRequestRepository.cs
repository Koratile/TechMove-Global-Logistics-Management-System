using Microsoft.EntityFrameworkCore;
using TechMoveGLMS.API.Data;
using TechMoveGLMS.API.Interfaces;
using TechMoveGLMS.API.Models;
using TechMoveGLMS.API.Patterns.Decorator;
using TechMoveGLMS.API.Patterns.Factory;
using TechMoveGLMS.API.Services;

namespace TechMoveGLMS.API.Repositories
{
    /// <summary>
    /// ServiceRequestRepository: Uses the Factory Pattern (from Part 2) to create
    /// service requests (Standard vs Express) and the Decorator Pattern to validate
    /// the contract before allowing a new request.
    /// </summary>
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrencyService _currencyService;

        public ServiceRequestRepository(ApplicationDbContext context, ICurrencyService currencyService)
        {
            _context = context;
            _currencyService = currencyService;
        }

        public async Task<IEnumerable<ServiceRequest>> GetAllAsync()
        {
            return await _context.ServiceRequests
                .Include(r => r.Contract)
                    .ThenInclude(c => c.Client)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
        }

        public async Task<ServiceRequest?> GetByIdAsync(int id)
        {
            return await _context.ServiceRequests
                .Include(r => r.Contract)
                    .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<ServiceRequest> CreateAsync(ServiceRequest request)
        {
            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        /// <summary>
        /// CreateWithValidationAsync: Full pipeline matching Part 2 logic.
        /// 1. Load contract from DB
        /// 2. Run Decorator validation chain (Status + Date)
        /// 3. Get live exchange rate via CurrencyService
        /// 4. Use Factory Pattern to create correct request type (Standard/Express)
        /// </summary>
        public async Task<(ServiceRequest? request, string? error)> CreateWithValidationAsync(
            int contractId, string description, decimal usdAmount, string serviceLevel)
        {
            // Step 1: Load contract
            var contract = await _context.Contracts.FindAsync(contractId);
            if (contract == null)
                return (null, $"Contract {contractId} not found.");

            // Step 2: Decorator validation chain (from Part 2)
            var validator = ValidatorChainBuilder.BuildServiceRequestValidator();
            var (isValid, errorMessage) = validator.Validate(contract);
            if (!isValid)
                return (null, errorMessage);

            // Step 3: Get live exchange rate (CurrencyService from Part 2)
            var exchangeRate = await _currencyService.GetUsdToZarRate();

            // Step 4: Factory Pattern - Standard or Express (from Part 2)
            var factory = ServiceRequestFactoryProvider.GetFactory(serviceLevel);
            var serviceRequest = factory.CreateRequest(contract, description, usdAmount, exchangeRate);

            _context.ServiceRequests.Add(serviceRequest);
            await _context.SaveChangesAsync();
            return (serviceRequest, null);
        }

        public async Task<ServiceRequest?> UpdateStatusAsync(int id, string newStatus)
        {
            var request = await _context.ServiceRequests.FindAsync(id);
            if (request == null) return null;

            request.Status = newStatus;
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var request = await _context.ServiceRequests.FindAsync(id);
            if (request == null) return false;

            _context.ServiceRequests.Remove(request);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ServiceRequest>> GetRecentAsync(int count)
        {
            return await _context.ServiceRequests
                .Include(r => r.Contract)
                    .ThenInclude(c => c.Client)
                .OrderByDescending(r => r.RequestDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.ServiceRequests.CountAsync();
        }
    }
}
