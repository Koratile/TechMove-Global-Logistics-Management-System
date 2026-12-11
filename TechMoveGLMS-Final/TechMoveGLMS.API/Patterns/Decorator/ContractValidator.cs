using TechMoveGLMS.API.Models;

namespace TechMoveGLMS.API.Patterns.Decorator
{
    // ── Decorator Pattern (Validation System) ─────────────────────────────
    // Moved from MVC layer into the API layer (Service/Business Logic layer).
    // Controllers delegate to repositories which use this chain.

    public interface IContractValidator
    {
        // Validates a contract and returns result with error message if invalid
        (bool IsValid, string ErrorMessage) Validate(Contract contract);
    }

    // Concrete Component - basic validation that all contracts must pass
    // This is the innermost validator that other decorators wrap
    public class BasicContractValidator : IContractValidator
    {
        public (bool IsValid, string ErrorMessage) Validate(Contract contract)
        {
            if (contract == null)
                return (false, "Contract cannot be null");

            // Rule: Start date cannot be after end date
            if (contract.StartDate > contract.EndDate)
                return (false, "Start date cannot be after end date");

            return (true, string.Empty);
        }
    }

    // Abstract Decorator - all decorators inherit from this
    public abstract class ContractValidatorDecorator : IContractValidator
    {
        protected readonly IContractValidator _inner;

        protected ContractValidatorDecorator(IContractValidator inner)
        {
            _inner = inner;
        }

        public abstract (bool IsValid, string ErrorMessage) Validate(Contract contract);
    }

    // Concrete Decorator 1: Checks contract status
    // BUSINESS RULE: Expired or OnHold contracts cannot be used
    public class StatusValidatorDecorator : ContractValidatorDecorator
    {
        public StatusValidatorDecorator(IContractValidator inner) : base(inner) { }

        public override (bool IsValid, string ErrorMessage) Validate(Contract contract)
        {
            var innerResult = _inner.Validate(contract);
            if (!innerResult.IsValid)
                return innerResult;

            if (contract.Status == "Expired")
                return (false, "Cannot perform action: Contract is expired");

            if (contract.Status == "OnHold")
                return (false, "Cannot perform action: Contract is on hold");

            return (true, string.Empty);
        }
    }

    // Concrete Decorator 2: Checks if contract end date has passed
    // Even if status is Active, contract may be expired by date
    public class DateValidatorDecorator : ContractValidatorDecorator
    {
        public DateValidatorDecorator(IContractValidator inner) : base(inner) { }

        public override (bool IsValid, string ErrorMessage) Validate(Contract contract)
        {
            var innerResult = _inner.Validate(contract);
            if (!innerResult.IsValid)
                return innerResult;

            // Compare dates only, not times (fixes time zone issues)
            var today = DateTime.UtcNow.Date;
            var endDate = contract.EndDate.Date;

            if (endDate < today)
                return (false, "Cannot perform action: Contract end date has passed");

            return (true, string.Empty);
        }
    }

    // Concrete Decorator 3: Checks if Service Level Agreement is specified
    public class SLAValidatorDecorator : ContractValidatorDecorator
    {
        public SLAValidatorDecorator(IContractValidator inner) : base(inner) { }

        public override (bool IsValid, string ErrorMessage) Validate(Contract contract)
        {
            var innerResult = _inner.Validate(contract);
            if (!innerResult.IsValid)
                return innerResult;

            if (string.IsNullOrWhiteSpace(contract.ServiceLevel))
                return (false, "Contract missing Service Level Agreement information");

            return (true, string.Empty);
        }
    }

    // Factory class to build validator chains
    public static class ValidatorChainBuilder
    {
        // Full chain: Basic => Status => Date => SLA
        public static IContractValidator BuildFullValidator()
        {
            var basic = new BasicContractValidator();
            var withStatus = new StatusValidatorDecorator(basic);
            var withDate = new DateValidatorDecorator(withStatus);
            var withSLA = new SLAValidatorDecorator(withDate);
            return withSLA;
        }

        // Lighter chain for service requests: Basic => Status => Date
        public static IContractValidator BuildServiceRequestValidator()
        {
            var basic = new BasicContractValidator();
            var withStatus = new StatusValidatorDecorator(basic);
            var withDate = new DateValidatorDecorator(withStatus);
            return withDate;
        }
    }
}
