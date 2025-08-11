using Microsoft.AspNetCore.SignalR;
using TelegramNewsAnalyzer.Services;
using TelegramNewsAnalyzer.Models;

namespace TelegramNewsAnalyzer.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IAIAnalysisService _aiService;

        public ChatHub(IAIAnalysisService aiService)
        {
            _aiService = aiService;
        }

        public async Task SendMessage(string sender, string content, bool isUser)
        {
            try
            {
                await Clients.All.SendAsync("ReceiveMessage", sender, content, DateTime.Now, isUser);
            }
            catch
            {
                // Log error if needed
            }
        }

        public async Task SendSystemMessage(string message)
        {
            try
            {
                await Clients.All.SendAsync("ReceiveMessage", "System", message, DateTime.Now, false);
            }
            catch
            {
                // Log error if needed
            }
        }

        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync("Connected", "به چت خوش آمدید!");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await Clients.All.SendAsync("UserDisconnected", Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
    }
}