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
                await client.ConnectAsync();
                
                var result = await client.Auth_SendCode(phoneNumber, 
                    int.Parse(Config("ApiId")), 
                    Config("ApiHash"), 
                    new CodeSettings());
                
                if (result is Auth_SentCode sentCode && sentCode.phone_code_hash != null)
                {
                    _clients[phoneNumber] = client;
                    _userSessions[phoneNumber] = sentCode.phone_code_hash;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending code: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> VerifyCodeAsync(string phoneNumber, string code)
        {
            try
            {
                if (!_clients.ContainsKey(phoneNumber) || !_userSessions.ContainsKey(phoneNumber))
                    return false;

                var client = _clients[phoneNumber];
                var phoneCodeHash = _userSessions[phoneNumber];
                
                var result = await client.Auth_SignIn(phoneNumber, phoneCodeHash, code, null);
                if (result != null)
                {
                    _userSessions.Remove(phoneNumber);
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

        public async Task<List<Models.Channel>> GetUserChannelsAsync(string phoneNumber)
        {
            try
            {
                if (!_clients.ContainsKey(phoneNumber))
                    return new List<Models.Channel>();

                var client = _clients[phoneNumber];
                var dialogs = await client.Messages_GetDialogs(DateTime.MinValue, 0, null, 100, 0L, null, false);
                
                var channels = new List<Models.Channel>();
                foreach (var dialog in dialogs.Dialogs)
                {
                    if (dialog.Peer is TL.PeerChannel peerChannel)
                    {
                        // Get channel info to access properties
                        try
                        {
                            var channel = await client.Channels_GetChannels(new[] { new InputChannel(peerChannel.channel_id, 0) });
                            if (channel.chats.Count > 0)
                            {
                                var tlChannel = channel.chats.Values.First() as TL.Channel;
                                if (tlChannel != null)
                                {
                                    channels.Add(new Models.Channel
                                    {
                                        Id = tlChannel.ID,
                                        Title = tlChannel.title,
                                        Username = tlChannel.username ?? "",
                                        MemberCount = tlChannel.participants_count
                                    });
                                }
                            }
                        }
                        catch
                        {
                            // Continue with next dialog if channel info can't be retrieved
                        }
                    }
                }
                return channels;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting channels: {ex.Message}");
                return new List<Models.Channel>();
            }
        }

        public async Task<List<Models.Message>> GetChannelMessagesAsync(string phoneNumber, List<long> channelIds, int messageCount)
        {
            try
            {
                if (!_clients.ContainsKey(phoneNumber))
                    return new List<Models.Message>();

                var client = _clients[phoneNumber];
                var messages = new List<Models.Message>();
                
                // Get channels to access access_hash
                var channels = await GetUserChannelsAsync(phoneNumber);
                var channelDict = channels.ToDictionary(c => c.Id);
                
                foreach (var channelId in channelIds)
                {
                    if (channelDict.TryGetValue(channelId, out var channel))
                    {
                        // We need to get the TL.Channel to access access_hash
                        var dialogs = await client.Messages_GetDialogs(DateTime.MinValue, 0, null, 100, 0L, null, false);
                        
                        // Find the dialog for this channel
                        var dialog = dialogs.Dialogs.FirstOrDefault(d => d.Peer is TL.PeerChannel pc && pc.channel_id == channelId);
                        if (dialog?.Peer is TL.PeerChannel peerChannel)
                        {
                            // Get channel info to access access_hash
                            try
                            {
                                var channelInfo = await client.Channels_GetChannels(new[] { new InputChannel(channelId, 0) });
                                if (channelInfo.chats.Count > 0)
                                {
                                    var tlChannel = channelInfo.chats.Values.First() as TL.Channel;
                                    if (tlChannel != null)
                                    {
                                        var inputChannel = new InputChannel(channelId, tlChannel.access_hash);
                                                                                var history = await client.Messages_GetHistory(inputChannel, 0, DateTime.MinValue, 0, messageCount, 0, 0, 0L);
                                        
                                        foreach (var msg in history.Messages)
                                        {
                                            if (msg is TL.Message message && !string.IsNullOrEmpty(message.message))
                                            {
                                                messages.Add(new Models.Message
                                                {
                                                    Id = message.ID,
                                                    ChannelId = channelId,
                                                    ChannelTitle = channel.Title,
                                                    Text = message.message,
                                                    Date = message.date
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                            catch
                            {
                                // Continue with next channel if info can't be retrieved
                            }
                        }
                    }
                }
                return messages;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting messages: {ex.Message}");
                return new List<Models.Message>();
            }
        }

        public Task<bool> IsUserAuthenticatedAsync(string phoneNumber)
        {
            return Task.FromResult(_clients.ContainsKey(phoneNumber));
        }

        public async Task LogoutAsync(string phoneNumber)
        {
            if (_clients.ContainsKey(phoneNumber))
            {
                var client = _clients[phoneNumber];
                client.Reset();
                _clients.Remove(phoneNumber);
            }
            _userSessions.Remove(phoneNumber);
        }

        private string Config(string what)
        {
            return _configuration[$"Telegram:{what}"] ?? throw new Exception($"Configuration 'Telegram:{what}' not found");
        }
    }
}