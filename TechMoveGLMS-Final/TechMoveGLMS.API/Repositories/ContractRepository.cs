using Microsoft.EntityFrameworkCore;
using TechMoveGLMS.API.Data;
using TechMoveGLMS.API.Interfaces;
using TechMoveGLMS.API.Models;
using TechMoveGLMS.API.Patterns.Decorator;
using TechMoveGLMS.API.Patterns.Observer;

namespace TechMoveGLMS.API.Repositories
{
    /// <summary>
    /// ContractRepository: Implements all DB access for Contracts.
    /// Uses the Decorator Pattern (from Part 2) to validate contracts
    /// and the Observer Pattern (from Part 2) to notify on status changes.
    /// Business logic lives HERE, not in controllers.
    /// </summary>
    public class ContractRepository : IContractRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ContractSubject _subject;

        public ContractRepository(ApplicationDbContext context, ContractSubject subject)
        {
            _context = context;
            _subject = subject;
        }

        public async Task<IEnumerable<Contract>> GetAllAsync(
            DateTime? startDate, DateTime? endDate, string? status)
        {
            var query = _context.Contracts
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(c => c.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(c => c.EndDate <= endDate.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status == status);

            return await query.OrderByDescending(c => c.StartDate).ToListAsync();
        }

        public async Task<Contract?> GetByIdAsync(int id)
        {
            return await _context.Contracts
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Contract> CreateAsync(Contract contract)
        {
            // Use Decorator chain (from Part 2) for full validation
            var validator = ValidatorChainBuilder.BuildFullValidator();
            var (isValid, errorMessage) = validator.Validate(contract);

            if (!isValid)
                throw new InvalidOperationException(errorMessage);

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();
            return contract;
        }

        public async Task<Contract?> UpdateStatusAsync(int id, string newStatus)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null) return null;

            var validStatuses = new[] { "Draft", "Active", "Expired", "OnHold" };
            if (!validStatuses.Contains(newStatus))
                throw new ArgumentException($"Invalid status '{newStatus}'. Valid values: Draft, Active, Expired, OnHold.");

            // Use Observer Pattern (from Part 2) to notify EmailNotifier, AuditLogger, BillingHandler
            _subject.UpdateContractStatus(contract, newStatus);

            await _context.SaveChangesAsync();
            return contract;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var contract = await _context.Contracts
                .Include(c => c.ServiceRequests)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract == null) return false;

            if (contract.ServiceRequests.Any())
                throw new InvalidOperationException("Cannot delete a contract with existing service requests.");

            _context.Contracts.Remove(contract);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Contract>> GetRecentAsync(int count)
        {
            return await _context.Contracts
                .Include(c => c.Client)
                .OrderByDescending(c => c.StartDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<int> GetExpiringCountAsync(int days)
        {
            var cutoff = DateTime.UtcNow.AddDays(days);
            return await _context.Contracts
                .CountAsync(c => c.EndDate <= cutoff && c.EndDate >= DateTime.UtcNow && c.Status == "Active");
        }
    }
}
