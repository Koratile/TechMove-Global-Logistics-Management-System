using System.ComponentModel.DataAnnotations;

namespace TechMoveGLMS.API.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Display(Name = "Phone Number")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Region is required")]
        public string Region { get; set; } = string.Empty;

        public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    }

    public class Contract
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Client is required")]
        [Display(Name = "Client")]
        public int ClientId { get; set; }

        public Client Client { get; set; } = null!;

        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        // Draft/Active: can create service requests
        // Expired/OnHold: CANNOT create service requests
        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; } = "Draft";

        [Display(Name = "Service Level")]
        public string ServiceLevel { get; set; } = "Standard";

        public string? PdfFileName { get; set; }
        public string? OriginalPdfName { get; set; }

        public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }

    public class ServiceRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Contract is required")]
        public int ContractId { get; set; }

        public Contract Contract { get; set; } = null!;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "USD amount is required")]
        [Range(0.01, 1000000, ErrorMessage = "Amount must be between $0.01 and $1,000,000")]
        [Display(Name = "Amount (USD)")]
        public decimal USDAmount { get; set; }

        [Display(Name = "Amount (ZAR)")]
        public decimal ZARAmount { get; set; }

        [Display(Name = "Exchange Rate Used")]
        public decimal ExchangeRateUsed { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        // Pending => Approved/Rejected => InProgress => Completed
        public string Status { get; set; } = "Pending";
    }
}
