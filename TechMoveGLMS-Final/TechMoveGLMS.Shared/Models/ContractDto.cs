namespace TechMoveGLMS.Shared.Models
{
    public class ContractDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Draft";
        public string ServiceLevel { get; set; } = "Standard";
        public string? PdfFileName { get; set; }
        public string? OriginalPdfName { get; set; }
        public List<ServiceRequestDto> ServiceRequests { get; set; } = new();
    }

    public class CreateContractDto
    {
        public int ClientId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Draft";
        public string ServiceLevel { get; set; } = "Standard";
    }

    public class PatchContractStatusDto
    {
        public string Status { get; set; } = string.Empty;
    }
}
