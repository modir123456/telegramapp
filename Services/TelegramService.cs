using WTelegram;
using TL;
using TelegramNewsAnalyzer.Models;
using Microsoft.Extensions.Configuration;

namespace TelegramNewsAnalyzer.Services
{
    public class TelegramService : ITelegramService
    {
        private readonly IConfiguration _configuration;
        private readonly Dictionary<string, Client> _clients = new();
        private readonly Dictionary<string, string> _userSessions = new();

        public TelegramService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendVerificationCodeAsync(string phoneNumber)
        {
            try
            {
                var client = new Client(Config);
                var result = await client.Login(phoneNumber);
                
                if (result == "verification_code")
                {
                    _clients[phoneNumber] = client;
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending verification code: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> VerifyCodeAsync(string phoneNumber, string code)
        {
            try
            {
                if (!_clients.ContainsKey(phoneNumber))
                    return false;

                var client = _clients[phoneNumber];
                var result = await client.Login(code);
                
                if (result == null)
                {
                    _userSessions[phoneNumber] = phoneNumber;
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error verifying code: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Channel>> GetUserChannelsAsync(string phoneNumber)
        {
            try
            {
                if (!_clients.ContainsKey(phoneNumber))
                    return new List<Channel>();

                var client = _clients[phoneNumber];
                var dialogs = await client.Messages_GetDialogs();
                
                var channels = new List<Channel>();
                foreach (var dialog in dialogs.dialogs)
                {
                    if (dialog.Peer is Channel channel)
                    {
                        channels.Add(new Channel
                        {
                            Id = channel.ID,
                            Title = channel.title,
                            Username = channel.username ?? "",
                            MemberCount = channel.participants_count ?? 0
                        });
                    }
                }
                
                return channels;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting channels: {ex.Message}");
                return new List<Channel>();
            }
        }

        public async Task<List<Message>> GetChannelMessagesAsync(string phoneNumber, List<long> channelIds, int messageCount)
        {
            try
            {
                if (!_clients.ContainsKey(phoneNumber))
                    return new List<Message>();

                var client = _clients[phoneNumber];
                var messages = new List<Message>();
                
                foreach (var channelId in channelIds)
                {
                    var inputChannel = new InputChannel { channel_id = channelId };
                    var history = await client.Messages_GetHistory(inputChannel, 0, 0, messageCount);
                    
                    foreach (var msg in history.Messages)
                    {
                        if (msg is Message message && !string.IsNullOrEmpty(message.message))
                        {
                            messages.Add(new Message
                            {
                                Id = message.ID,
                                ChannelId = channelId,
                                ChannelTitle = GetChannelTitle(channelId, phoneNumber),
                                Text = message.message,
                                Date = DateTimeOffset.FromUnixTimeSeconds(message.date).DateTime
                            });
                        }
                    }
                }
                
                return messages;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting messages: {ex.Message}");
                return new List<Message>();
            }
        }

        public async Task<bool> IsUserAuthenticatedAsync(string phoneNumber)
        {
            return _userSessions.ContainsKey(phoneNumber);
        }

        public async Task LogoutAsync(string phoneNumber)
        {
            if (_clients.ContainsKey(phoneNumber))
            {
                _clients[phoneNumber].Dispose();
                _clients.Remove(phoneNumber);
            }
            
            _userSessions.Remove(phoneNumber);
        }

        private string GetChannelTitle(long channelId, string phoneNumber)
        {
            var channels = GetUserChannelsAsync(phoneNumber).Result;
            return channels.FirstOrDefault(c => c.Id == channelId)?.Title ?? "Unknown Channel";
        }

        private string Config(string what)
        {
            switch (what)
            {
                case "api_id": return _configuration["Telegram:ApiId"];
                case "api_hash": return _configuration["Telegram:ApiHash"];
                case "phone_number": return _configuration["Telegram:PhoneNumber"];
                case "session_pathname": return _configuration["Telegram:SessionPath"];
                default: return null;
            }
        }
    }
}