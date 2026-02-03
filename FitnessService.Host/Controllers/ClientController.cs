using FitnessService.BL.Interfaces;
using FitnessService.Models.Entities;
using FitnessService.Models.Requests;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FitnessService.Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;
        private readonly ILogger<ClientController> _logger;
        private readonly IValidator<AddClientRequest> _validator;

        public ClientController(
            IClientService clientService,
            ILogger<ClientController> logger,
            IValidator<AddClientRequest> validator)
        {
            _clientService = clientService;
            _logger = logger;
            _validator = validator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult GetAllClients()
        {
            var clients = _clientService.GetAll();

            if (clients?.Count == 0) return NoContent();

            return Ok(clients);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetClientById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Id must be greater than zero.");
            }

            var client = _clientService.GetById(id);

            if (client == null) return NotFound();

            return Ok(client);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddClient([FromBody] AddClientRequest? request)
        {
            if (request == null)
            {
                return BadRequest("Client cannot be null.");
            }

            var validationResult = _validator.Validate(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var client = new Client
            {
                Name = request.Name,
                Email = request.Email
            };

            _clientService.Add(client);

            return CreatedAtAction(nameof(GetClientById), new { id = client.Id }, client);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult DeleteClient(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Id must be greater than zero.");
            }

            _clientService.Delete(id);

            return Ok();
        }
    }
}
