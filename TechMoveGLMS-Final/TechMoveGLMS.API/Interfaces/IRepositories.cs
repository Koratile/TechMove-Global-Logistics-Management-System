using TechMoveGLMS.API.Models;

namespace TechMoveGLMS.API.Interfaces
{
    public interface IContractRepository
    {
        Task<IEnumerable<Contract>> GetAllAsync(DateTime? startDate, DateTime? endDate, string? status);
        Task<Contract?> GetByIdAsync(int id);
        Task<Contract> CreateAsync(Contract contract);
        Task<Contract?> UpdateStatusAsync(int id, string newStatus);
        Task<bool> DeleteAsync(int id);
        Task<List<Contract>> GetRecentAsync(int count);
        Task<int> GetExpiringCountAsync(int days);
    }

    public interface IClientRepository
    {
        Task<IEnumerable<Client>> GetAllAsync();
        Task<Client?> GetByIdAsync(int id);
        Task<Client> CreateAsync(Client client);
        Task<bool> DeleteAsync(int id);
        Task<int> GetCountAsync();
    }

    public interface IServiceRequestRepository
    {
        Task<IEnumerable<ServiceRequest>> GetAllAsync();
        Task<ServiceRequest?> GetByIdAsync(int id);
        Task<ServiceRequest> CreateAsync(ServiceRequest request);
        Task<ServiceRequest?> UpdateStatusAsync(int id, string newStatus);
        Task<bool> DeleteAsync(int id);
        Task<List<ServiceRequest>> GetRecentAsync(int count);
        Task<int> GetCountAsync();
    }
}
