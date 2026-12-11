namespace TechMoveGLMS.Web.Models
{
    // ContractCreateViewModel: Introduced in Part 2 to fix the FullName razor error.
    // Wraps CreateContractDto and adds a SelectList for client dropdown.
    public class ContractCreateViewModel
    {
        public int ClientId { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today.AddYears(1);
        public string Status { get; set; } = "Draft";
        public string ServiceLevel { get; set; } = "Standard";

        // SelectList items for the client dropdown (Id + FullName)
        public List<ClientSelectItem> Clients { get; set; } = new();
    }

    public class ClientSelectItem
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
