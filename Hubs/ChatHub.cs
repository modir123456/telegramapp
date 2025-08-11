using Microsoft.AspNetCore.SignalR;
using TelegramNewsAnalyzer.Models;
using TelegramNewsAnalyzer.Services;

namespace TelegramNewsAnalyzer.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ITelegramService _telegramService;
        private readonly IAIAnalysisService _aiService;

        public ChatHub(ITelegramService telegramService, IAIAnalysisService aiService)
        {
            _telegramService = telegramService;
            _aiService = aiService;
        }

        public async Task SendMessage(string userInput, string phoneNumber)
        {
            try
            {
                var response = await _aiService.GenerateResponseAsync(userInput, new List<Message>());
                
                await Clients.Caller.SendAsync("ReceiveMessage", "AI Assistant", response, DateTime.Now, false);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("ReceiveMessage", "System", "خطا در پردازش پیام", DateTime.Now, false);
            }
        }

        public async Task GetChannelMessages(List<long> channelIds, int messageCount, string userContext)
        {
            try
            {
                // This would need to be implemented with proper user authentication
                // For now, we'll just acknowledge the request
                await Clients.Caller.SendAsync("MessagesReceived", "درخواست دریافت پیام‌ها ثبت شد");
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", "خطا در دریافت پیام‌ها");
            }
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
            await Clients.Caller.SendAsync("Connected", "به چت متصل شدید");
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}