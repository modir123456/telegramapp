using TelegramNewsAnalyzer.Models;

namespace TelegramNewsAnalyzer.Services
{
    public interface IAIAnalysisService
    {
        Task<Message> AnalyzeMessageAsync(Message message, string userContext);
        Task<string> GenerateResponseAsync(string userInput, List<Message> context);
        Task<List<Message>> BatchAnalyzeMessagesAsync(List<Message> messages, string userContext);
    }
}