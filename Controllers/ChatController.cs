using Microsoft.AspNetCore.Mvc;
using TelegramNewsAnalyzer.Models;
using TelegramNewsAnalyzer.Services;
using Microsoft.AspNetCore.Http;

namespace TelegramNewsAnalyzer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly ITelegramService _telegramService;
        private readonly IAIAnalysisService _aiService;

        public ChatController(ITelegramService telegramService, IAIAnalysisService aiService)
        {
            _telegramService = telegramService;
            _aiService = aiService;
        }

        [HttpPost("getMessages")]
        public async Task<IActionResult> GetMessages([FromBody] GetMessagesRequest request)
        {
            try
            {
                var phoneNumber = HttpContext.Session.GetString("PhoneNumber");
                if (string.IsNullOrEmpty(phoneNumber))
                {
                    return Unauthorized();
                }

                var messages = await _telegramService.GetChannelMessagesAsync(
                    phoneNumber, 
                    request.ChannelIds, 
                    request.MessageCount
                );

                // Analyze messages with AI
                var analyzedMessages = await _aiService.BatchAnalyzeMessagesAsync(
                    messages, 
                    request.UserContext ?? ""
                );

                return Ok(new
                {
                    success = true,
                    messages = analyzedMessages,
                    count = analyzedMessages.Count
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            try
            {
                var phoneNumber = HttpContext.Session.GetString("PhoneNumber");
                if (string.IsNullOrEmpty(phoneNumber))
                {
                    return Unauthorized();
                }

                var response = await _aiService.GenerateResponseAsync(
                    request.UserInput, 
                    request.Context ?? new List<Message>()
                );

                return Ok(new
                {
                    success = true,
                    response = response,
                    timestamp = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpGet("channels")]
        public async Task<IActionResult> GetChannels()
        {
            try
            {
                var phoneNumber = HttpContext.Session.GetString("PhoneNumber");
                if (string.IsNullOrEmpty(phoneNumber))
                {
                    return Unauthorized();
                }

                var channels = await _telegramService.GetUserChannelsAsync(phoneNumber);

                return Ok(new
                {
                    success = true,
                    channels = channels,
                    count = channels.Count
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }
    }

    public class GetMessagesRequest
    {
        public List<long> ChannelIds { get; set; } = new();
        public int MessageCount { get; set; } = 10;
        public string? UserContext { get; set; }
    }

    public class ChatRequest
    {
        public string UserInput { get; set; } = string.Empty;
        public List<Message>? Context { get; set; }
    }
}