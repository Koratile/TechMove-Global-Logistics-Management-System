using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechMoveGLMS.API.Interfaces;
using TechMoveGLMS.API.Models;
using TechMoveGLMS.Shared.Models;

namespace TechMoveGLMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ContractsController : ControllerBase
    {
        private readonly IContractRepository _contractRepo;
        private readonly ILogger<ContractsController> _logger;

        public ContractsController(IContractRepository contractRepo, ILogger<ContractsController> logger)
        {
            _contractRepo = contractRepo;
            _logger = logger;
        }

        // GET /api/contracts?startDate=2024-01-01&endDate=2025-12-31&status=Active
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ContractDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] string? status)
        {
            var contracts = await _contractRepo.GetAllAsync(startDate, endDate, status);
            return Ok(contracts.Select(MapToDto));
        }

        // GET /api/contracts/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ContractDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var contract = await _contractRepo.GetByIdAsync(id);
            if (contract == null)
                return NotFound(new { message = $"Contract {id} not found." });
            return Ok(MapToDto(contract));
        }

        // POST /api/contracts
        [HttpPost]
        [ProducesResponseType(typeof(ContractDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateContractDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var contract = new Contract
                {
                    ClientId = dto.ClientId,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    Status = dto.Status,
                    ServiceLevel = dto.ServiceLevel
                };

                var created = await _contractRepo.CreateAsync(contract);
                var result = await _contractRepo.GetByIdAsync(created.Id);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToDto(result!));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PATCH /api/contracts/5/status
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(typeof(ContractDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] PatchContractStatusDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Status))
                return BadRequest(new { message = "Status is required." });

            try
            {
                var updated = await _contractRepo.UpdateStatusAsync(id, dto.Status);
                if (updated == null)
                    return NotFound(new { message = $"Contract {id} not found." });

                var result = await _contractRepo.GetByIdAsync(id);
                return Ok(MapToDto(result!));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE /api/contracts/5
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _contractRepo.DeleteAsync(id);
                if (!deleted)
                    return NotFound(new { message = $"Contract {id} not found." });
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET /api/contracts/recent?count=5  (used by dashboard)
        [HttpGet("recent")]
        [ProducesResponseType(typeof(IEnumerable<ContractDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRecent([FromQuery] int count = 5)
        {
            var contracts = await _contractRepo.GetRecentAsync(count);
            return Ok(contracts.Select(MapToDto));
        }

        // GET /api/contracts/stats  (used by dashboard)
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var all = await _contractRepo.GetAllAsync(null, null, null);
            var list = all.ToList();
            return Ok(new
            {
                total = list.Count,
                active = list.Count(c => c.Status == "Active"),
                draft = list.Count(c => c.Status == "Draft"),
                expired = list.Count(c => c.Status == "Expired"),
                onHold = list.Count(c => c.Status == "OnHold")
            });
        }

        // GET /api/contracts/expiring?days=30  (used by dashboard)
        [HttpGet("expiring")]
        public async Task<IActionResult> GetExpiring([FromQuery] int days = 30)
        {
            var count = await _contractRepo.GetExpiringCountAsync(days);
            return Ok(count);
        }

        private static ContractDto MapToDto(Contract c) => new ContractDto
        {
            Id = c.Id,
            ClientId = c.ClientId,
            ClientName = c.Client != null ? $"{c.Client.FirstName} {c.Client.LastName}" : string.Empty,
            StartDate = c.StartDate,
            EndDate = c.EndDate,
            Status = c.Status,
            ServiceLevel = c.ServiceLevel,
            PdfFileName = c.PdfFileName,
            OriginalPdfName = c.OriginalPdfName,
            ServiceRequests = c.ServiceRequests.Select(sr => new ServiceRequestDto
            {
                Id = sr.Id,
                ContractId = sr.ContractId,
                Description = sr.Description,
                USDAmount = sr.USDAmount,
                ZARAmount = sr.ZARAmount,
                ExchangeRateUsed = sr.ExchangeRateUsed,
                RequestDate = sr.RequestDate,
                Status = sr.Status
            }).ToList()
        };
    }
}
