using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechMoveGLMS.API.Interfaces;
using TechMoveGLMS.API.Repositories;
using TechMoveGLMS.Shared.Models;

namespace TechMoveGLMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly IServiceRequestRepository _requestRepo;
        private readonly ServiceRequestRepository _concreteRepo;
        private readonly ILogger<ServiceRequestsController> _logger;

        public ServiceRequestsController(
            IServiceRequestRepository requestRepo,
            ServiceRequestRepository concreteRepo,
            ILogger<ServiceRequestsController> logger)
        {
            _requestRepo = requestRepo;
            _concreteRepo = concreteRepo;
            _logger = logger;
        }

        // GET /api/servicerequests
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ServiceRequestDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var requests = await _requestRepo.GetAllAsync();
            return Ok(requests.Select(MapToDto));
        }

        // GET /api/servicerequests/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ServiceRequestDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _requestRepo.GetByIdAsync(id);
            if (request == null)
                return NotFound(new { message = $"Service request {id} not found." });
            return Ok(MapToDto(request));
        }

        // POST /api/servicerequests
        // Uses: Decorator (validate contract) + CurrencyService (live rate) + Factory (Standard/Express)
        [HttpPost]
        [ProducesResponseType(typeof(ServiceRequestDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create([FromBody] CreateServiceRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (request, error) = await _concreteRepo.CreateWithValidationAsync(
                dto.ContractId, dto.Description, dto.USDAmount, dto.ServiceLevel);

            if (error != null)
            {
                // 404 if contract not found, 400 for validation errors
                if (error.Contains("not found"))
                    return NotFound(new { message = error });
                return BadRequest(new { message = error });
            }

            var result = await _requestRepo.GetByIdAsync(request!.Id);
            return CreatedAtAction(nameof(GetById), new { id = request.Id }, MapToDto(result!));
        }

        // PATCH /api/servicerequests/5/status
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(typeof(ServiceRequestDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] PatchContractStatusDto dto)
        {
            var updated = await _requestRepo.UpdateStatusAsync(id, dto.Status);
            if (updated == null)
                return NotFound(new { message = $"Service request {id} not found." });

            var result = await _requestRepo.GetByIdAsync(id);
            return Ok(MapToDto(result!));
        }

        // DELETE /api/servicerequests/5
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _requestRepo.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Service request {id} not found." });
            return NoContent();
        }

        // GET /api/servicerequests/recent?count=5
        [HttpGet("recent")]
        public async Task<IActionResult> GetRecent([FromQuery] int count = 5)
        {
            var requests = await _concreteRepo.GetRecentAsync(count);
            return Ok(requests.Select(MapToDto));
        }

        // GET /api/servicerequests/count
        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            return Ok(await _requestRepo.GetCountAsync());
        }

        private static ServiceRequestDto MapToDto(
            TechMoveGLMS.API.Models.ServiceRequest r) => new ServiceRequestDto
        {
            Id = r.Id,
            ContractId = r.ContractId,
            Description = r.Description,
            USDAmount = r.USDAmount,
            ZARAmount = r.ZARAmount,
            ExchangeRateUsed = r.ExchangeRateUsed,
            RequestDate = r.RequestDate,
            Status = r.Status
        };
    }
}
