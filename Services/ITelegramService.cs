using TelegramNewsAnalyzer.Models;

namespace TelegramNewsAnalyzer.Services
{
    public interface ITelegramService
    {
        Task<bool> SendVerificationCodeAsync(string phoneNumber);
        Task<bool> VerifyCodeAsync(string phoneNumber, string code);
        Task<List<Channel>> GetUserChannelsAsync(string phoneNumber);
        Task<List<Message>> GetChannelMessagesAsync(string phoneNumber, List<long> channelIds, int messageCount);
        Task<bool> IsUserAuthenticatedAsync(string phoneNumber);
        Task LogoutAsync(string phoneNumber);
    }
}