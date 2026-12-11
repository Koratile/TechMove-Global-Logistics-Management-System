namespace TechMoveGLMS.Shared.Models
{
    public class ServiceRequestDto
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal USDAmount { get; set; }
        public decimal ZARAmount { get; set; }
        public decimal ExchangeRateUsed { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } = "Pending";
    }

    public class CreateServiceRequestDto
    {
        public int ContractId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal USDAmount { get; set; }
        public string ServiceLevel { get; set; } = "standard";
    }
}
