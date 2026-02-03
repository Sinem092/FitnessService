using FitnessService.BL.Interfaces;
using FitnessService.Models.Entities;
using FitnessService.Models.Requests;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FitnessService.Host.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly ILogger<SubscriptionController> _logger;
        private readonly IValidator<AddSubscriptionRequest> _validator;

        public SubscriptionController(
            ISubscriptionService subscriptionService,
            ILogger<SubscriptionController> logger,
            IValidator<AddSubscriptionRequest> validator)
        {
            _subscriptionService = subscriptionService;
            _logger = logger;
            _validator = validator;
        }

        [HttpGet]
        public ActionResult<List<Subscription>> GetAllSubscriptions()
        {
            try
            {
                var subscriptions = _subscriptionService.GetAllSubscriptions();
                return Ok(subscriptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all subscriptions");
                return StatusCode(500, "An error occurred while retrieving subscriptions");
            }
        }

        [HttpGet("{id}")]
        public ActionResult<Subscription> GetSubscriptionById(int id)
        {
            try
            {
                var subscription = _subscriptionService.GetSubscriptionById(id);
                if (subscription == null)
                {
                    return NotFound($"Subscription with id {id} not found");
                }
                return Ok(subscription);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving subscription with id {Id}", id);
                return StatusCode(500, "An error occurred while retrieving the subscription");
            }
        }

        [HttpGet("client/{clientId}")]
        public ActionResult<List<Subscription>> GetSubscriptionsByClientId(int clientId)
        {
            try
            {
                var subscriptions = _subscriptionService.GetSubscriptionsByClientId(clientId);
                return Ok(subscriptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving subscriptions for client {ClientId}", clientId);
                return StatusCode(500, "An error occurred while retrieving subscriptions");
            }
        }

        [HttpPost]
        public ActionResult<Subscription> AddSubscription([FromBody] AddSubscriptionRequest request)
        {
            if (request == null)
            {
                return BadRequest("Subscription data is required");
            }

            var validationResult = _validator.Validate(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var subscription = _subscriptionService.CreateSubscription(
                request.ClientId,
                request.StartDate,
                request.EndDate,
                request.PlanType);

            if (subscription == null)
            {
                return BadRequest("Client not found");
            }

            return CreatedAtAction(nameof(GetSubscriptionById), new { id = subscription.Id }, subscription);
        }

        [HttpPost("{id}/deactivate")]
        public IActionResult DeactivateSubscription(int id)
        {
            try
            {
                var subscription = _subscriptionService.GetSubscriptionById(id);
                if (subscription == null)
                {
                    return NotFound($"Subscription with id {id} not found");
                }

                if (!subscription.IsActive)
                {
                    return BadRequest("Subscription is already deactivated");
                }

                _subscriptionService.DeactivateSubscription(id);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating subscription {Id}", id);
                return StatusCode(500, "An error occurred while deactivating the subscription");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteSubscription(int id)
        {
            try
            {
                var subscription = _subscriptionService.GetSubscriptionById(id);
                if (subscription == null)
                {
                    return NotFound($"Subscription with id {id} not found");
                }

                _subscriptionService.DeleteSubscription(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting subscription with id {Id}", id);
                return StatusCode(500, "An error occurred while deleting the subscription");
            }
        }
    }
}
