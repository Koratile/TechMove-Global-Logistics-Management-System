using TechMoveGLMS.API.Models;

namespace TechMoveGLMS.API.Patterns.Observer
{
    // ── Observer Pattern (Contract Status Changes) ────────────────────────
    // Moved from MVC layer into the API layer.
    // The ContractRepository calls ContractSubject.UpdateContractStatus()
    // which automatically notifies all registered observers.

    // Observer interface - all observers must implement this
    public interface IContractObserver
    {
        void OnContractStatusChanged(Contract contract, string oldStatus, string newStatus);
    }

    // Concrete Observer 1: Sends email notifications
    public class EmailNotifier : IContractObserver
    {
        private readonly ILogger<EmailNotifier> _logger;

        public EmailNotifier(ILogger<EmailNotifier> logger)
        {
            _logger = logger;
        }

        public void OnContractStatusChanged(Contract contract, string oldStatus, string newStatus)
        {
            // In production this would send a real email via SMTP/SendGrid
            _logger.LogInformation(
                "[EMAIL] Contract {ContractId} for Client {ClientId} changed from {OldStatus} to {NewStatus}",
                contract.Id, contract.ClientId, oldStatus, newStatus);
        }
    }

    // Concrete Observer 2: Logs all status changes for compliance audit trail
    public class AuditLogger : IContractObserver
    {
        private readonly ILogger<AuditLogger> _logger;
        private readonly string _logPath;

        public AuditLogger(ILogger<AuditLogger> logger, string logPath = "contracts_audit.log")
        {
            _logger = logger;
            _logPath = logPath;
        }

        public void OnContractStatusChanged(Contract contract, string oldStatus, string newStatus)
        {
            var logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | Contract {contract.Id} | {oldStatus} → {newStatus}";
            try
            {
                File.AppendAllText(_logPath, logEntry + Environment.NewLine);
            }
            catch
            {
                // Don't crash the API if the log file write fails
            }
            _logger.LogInformation("[AUDIT] {Entry}", logEntry);
        }
    }

    // Concrete Observer 3: Handles billing implications of status changes
    public class BillingHandler : IContractObserver
    {
        private readonly ILogger<BillingHandler> _logger;

        public BillingHandler(ILogger<BillingHandler> logger)
        {
            _logger = logger;
        }

        public void OnContractStatusChanged(Contract contract, string oldStatus, string newStatus)
        {
            if (newStatus == "Expired")
            {
                _logger.LogInformation("[BILLING] Suspending invoices for Contract {ContractId}", contract.Id);
                // In real system: call billing API to pause invoicing
            }
            else if (newStatus == "OnHold")
            {
                _logger.LogInformation("[BILLING] Holding invoices for Contract {ContractId}", contract.Id);
            }
            else if (newStatus == "Active" && oldStatus == "OnHold")
            {
                _logger.LogInformation("[BILLING] Resuming invoices for Contract {ContractId}", contract.Id);
            }
        }
    }

    // Subject (Observable) - maintains list of observers and notifies them
    public class ContractSubject
    {
        private readonly List<IContractObserver> _observers = new();

        public void Attach(IContractObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IContractObserver observer)
        {
            _observers.Remove(observer);
        }

        private void NotifyObservers(Contract contract, string oldStatus, string newStatus)
        {
            foreach (var observer in _observers)
            {
                observer.OnContractStatusChanged(contract, oldStatus, newStatus);
            }
        }

        // Called by ContractRepository when status changes
        public void UpdateContractStatus(Contract contract, string newStatus)
        {
            var oldStatus = contract.Status;
            if (oldStatus == newStatus) return;

            contract.Status = newStatus;
            NotifyObservers(contract, oldStatus, newStatus);
        }
    }
}
