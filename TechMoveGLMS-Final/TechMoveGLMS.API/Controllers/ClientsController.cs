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
    public class ClientsController : ControllerBase
    {
        private readonly IClientRepository _clientRepo;
        private readonly ILogger<ClientsController> _logger;

        public ClientsController(IClientRepository clientRepo, ILogger<ClientsController> logger)
        {
            _clientRepo = clientRepo;
            _logger = logger;
        }

        // GET /api/clients
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ClientDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _clientRepo.GetAllAsync();
            return Ok(clients.Select(MapToDto));
        }

        // GET /api/clients/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _clientRepo.GetByIdAsync(id);
            if (client == null)
                return NotFound(new { message = $"Client {id} not found." });
            return Ok(MapToDto(client));
        }

        // POST /api/clients
        [HttpPost]
        [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateClientDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var client = new Client
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                    Region = dto.Region
                };

                var created = await _clientRepo.CreateAsync(client);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToDto(created));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating client");
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE /api/clients/5
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _clientRepo.DeleteAsync(id);
                if (!deleted)
                    return NotFound(new { message = $"Client {id} not found." });
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET /api/clients/count
        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            return Ok(await _clientRepo.GetCountAsync());
        }

        private static ClientDto MapToDto(Client c) => new ClientDto
        {
            Id = c.Id,
            FirstName = c.FirstName,
            LastName = c.LastName,
            Email = c.Email,
            PhoneNumber = c.PhoneNumber,
            Region = c.Region,
            ContractCount = c.Contracts?.Count ?? 0
        };
    }
}
