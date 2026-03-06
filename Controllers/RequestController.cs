using Microsoft.AspNetCore.Mvc;
using Confluent.Kafka;
using System.Text.Json;

namespace distributed_rate_limiter.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RequestController : ControllerBase
    {
        private readonly IProducer<string, string> _producer;

        public RequestController(IProducer<string, string> producer)
        {
            _producer = producer;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> SendRequest(string userId)
        {
            var message = new
            {
                UserId = userId,
                Timestamp = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(message);

            await _producer.ProduceAsync("rate-limit-topic", new Message<string, string>
            {
                Key = userId,
                Value = json
            });

            return Ok($"Queued request for {userId}");
        }
    }
}