using WTelegram;
using TL;
using TelegramNewsAnalyzer.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace TelegramNewsAnalyzer.Services
{
    public class TelegramService : ITelegramService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<TelegramService> _logger;
        private readonly Dictionary<string, Client> _clients = new();
        private readonly Dictionary<string, string> _userSessions = new();

        public TelegramService(IConfiguration configuration, ILogger<TelegramService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendVerificationCodeAsync(string phoneNumber)
        {
            try
            {
                _logger.LogInformation("Sending verification code to {PhoneNumber}", phoneNumber);
                
                var client = new Client(Config);
                await client.ConnectAsync();

                // Send verification code
                var result = await client.Auth_SendCode(phoneNumber, 
                    int.Parse(Config("ApiId")), 
                    Config("ApiHash"), 
                    new CodeSettings());
                
                if (result is Auth_SentCode sentCode && sentCode.phone_code_hash != null)
                {
                    _clients[phoneNumber] = client;
                    _userSessions[phoneNumber] = sentCode.phone_code_hash;
                    _logger.LogInformation("Verification code sent successfully to {PhoneNumber}", phoneNumber);
                    return true;
                }
                
                _logger.LogWarning("Failed to send verification code to {PhoneNumber}", phoneNumber);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending verification code to {PhoneNumber}", phoneNumber);
                return false;
            }
        }

        public async Task<bool> VerifyCodeAsync(string phoneNumber, string code)
        {
            try
            {
                _logger.LogInformation("Verifying code for {PhoneNumber}", phoneNumber);
                
                if (!_clients.ContainsKey(phoneNumber) || !_userSessions.ContainsKey(phoneNumber))
                {
                    _logger.LogWarning("No client or session found for {PhoneNumber}", phoneNumber);
                    return false;
                }

                var client = _clients[phoneNumber];
                var phoneCodeHash = _userSessions[phoneNumber];

                var result = await client.Auth_SignIn(phoneNumber, phoneCodeHash, code);
                
                if (result is Auth_Authorization auth && auth.user != null)
                {
                    _logger.LogInformation("Successfully verified and signed in {PhoneNumber}", phoneNumber);
                    _userSessions.Remove(phoneNumber); // Remove session hash after successful login
                    return true;
                }
                
                _logger.LogWarning("Failed to verify code for {PhoneNumber}", phoneNumber);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying code for {PhoneNumber}", phoneNumber);
                return false;
            }
        }

        public async Task<List<Models.Channel>> GetUserChannelsAsync(string phoneNumber)
        {
            try
            {
                _logger.LogInformation("Getting channels for {PhoneNumber}", phoneNumber);
                
                if (!_clients.ContainsKey(phoneNumber))
                {
                    _logger.LogWarning("No client found for {PhoneNumber}", phoneNumber);
                    return new List<Models.Channel>();
                }

                var client = _clients[phoneNumber];
                var channels = new List<Models.Channel>();
                
                try
                {
                    // Get dialogs
                    var dialogs = await client.Messages_GetDialogs();
                    
                    _logger.LogInformation("Retrieved {DialogCount} dialogs for {PhoneNumber}", dialogs.Dialogs.Length, phoneNumber);
                    
                    // Process each dialog
                    foreach (var dialog in dialogs.Dialogs)
                    {
                        if (dialog.Peer is TL.PeerChannel peerChannel)
                        {
                            try
                            {
                                // Try to get channel details
                                var channelResult = await client.Channels_GetChannels(new[] { new InputChannel(peerChannel.channel_id, 0) });
                                if (channelResult.chats.Count > 0)
                                {
                                    var tlChannel = channelResult.chats.Values.First() as TL.Channel;
                                    if (tlChannel != null)
                                    {
                                        var channel = new Models.Channel
                                        {
                                            Id = tlChannel.ID,
                                            Title = tlChannel.title ?? "بدون نام",
                                            Username = tlChannel.username ?? "",
                                            MemberCount = tlChannel.participants_count
                                        };
                                        
                                        channels.Add(channel);
                                        _logger.LogDebug("Added channel: {ChannelTitle} (ID: {ChannelId})", channel.Title, channel.Id);
                                    }
                                }
                            }
                            catch (Exception channelEx)
                            {
                                _logger.LogDebug(channelEx, "Could not get channel info for channel {ChannelId}", peerChannel.channel_id);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error getting dialogs, returning empty list");
                    return new List<Models.Channel>();
                }
                
                _logger.LogInformation("Successfully retrieved {ChannelCount} channels for {PhoneNumber}", 
                    channels.Count, phoneNumber);
                
                return channels.OrderBy(c => c.Title).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting channels for {PhoneNumber}", phoneNumber);
                return new List<Models.Channel>();
            }
        }

        public async Task<List<Models.Message>> GetChannelMessagesAsync(string phoneNumber, List<long> channelIds, int messageCount)
        {
            try
            {
                _logger.LogInformation("Getting {MessageCount} messages from {ChannelCount} channels for {PhoneNumber}", 
                    messageCount, channelIds.Count, phoneNumber);
                
                if (!_clients.ContainsKey(phoneNumber))
                {
                    _logger.LogWarning("No client found for {PhoneNumber}", phoneNumber);
                    return new List<Models.Message>();
                }

                var client = _clients[phoneNumber];
                var messages = new List<Models.Message>();
                
                // Get channels info first
                var channels = await GetUserChannelsAsync(phoneNumber);
                var channelDict = channels.ToDictionary(c => c.Id);
                
                foreach (var channelId in channelIds)
                {
                    try
                    {
                        if (channelDict.TryGetValue(channelId, out var channel))
                        {
                            _logger.LogDebug("Getting messages from channel: {ChannelTitle} (ID: {ChannelId})", channel.Title, channelId);
                            
                            try
                            {
                                // Get channel info to get access hash
                                var channelResult = await client.Channels_GetChannels(new[] { new InputChannel(channelId, 0) });
                                if (channelResult.chats.Count > 0)
                                {
                                    var tlChannel = channelResult.chats.Values.First() as TL.Channel;
                                    if (tlChannel != null)
                                    {
                                        var inputChannel = new InputChannel(channelId, tlChannel.access_hash);
                                        var history = await client.Messages_GetHistory(inputChannel, 0, DateTime.MinValue, 0, messageCount, 0, 0, 0L);
                                        
                                        var channelMessages = 0;
                                        foreach (var msg in history.Messages)
                                        {
                                            if (msg is TL.Message message && !string.IsNullOrWhiteSpace(message.message))
                                            {
                                                messages.Add(new Models.Message
                                                {
                                                    Id = message.ID,
                                                    ChannelId = channelId,
                                                    ChannelTitle = channel.Title,
                                                    Text = message.message.Trim(),
                                                    Date = message.date
                                                });
                                                channelMessages++;
                                            }
                                        }
                                        
                                        _logger.LogDebug("Retrieved {MessageCount} messages from {ChannelTitle}", channelMessages, channel.Title);
                                    }
                                }
                            }
                            catch (Exception channelEx)
                            {
                                _logger.LogError(channelEx, "Error getting messages from channel {ChannelId}", channelId);
                            }
                        }
                        else
                        {
                            _logger.LogWarning("Channel with ID {ChannelId} not found in user's channels", channelId);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing channel {ChannelId}", channelId);
                    }
                }
                
                _logger.LogInformation("Successfully retrieved {TotalMessages} messages from {ChannelCount} channels for {PhoneNumber}", 
                    messages.Count, channelIds.Count, phoneNumber);
                
                return messages.OrderByDescending(m => m.Date).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting messages for {PhoneNumber}", phoneNumber);
                return new List<Models.Message>();
            }
        }

        public Task<bool> IsUserAuthenticatedAsync(string phoneNumber)
        {
            var isAuthenticated = _clients.ContainsKey(phoneNumber);
            _logger.LogDebug("Authentication check for {PhoneNumber}: {IsAuthenticated}", phoneNumber, isAuthenticated);
            return Task.FromResult(isAuthenticated);
        }

        public async Task LogoutAsync(string phoneNumber)
        {
            try
            {
                _logger.LogInformation("Logging out {PhoneNumber}", phoneNumber);
                
                if (_clients.ContainsKey(phoneNumber))
                {
                    var client = _clients[phoneNumber];
                    try
                    {
                        await client.Auth_LogOut();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error during logout API call for {PhoneNumber}", phoneNumber);
                    }
                    
                    client.Reset();
                    _clients.Remove(phoneNumber);
                }
                _userSessions.Remove(phoneNumber);
                
                _logger.LogInformation("Successfully logged out {PhoneNumber}", phoneNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout for {PhoneNumber}", phoneNumber);
            }
        }

        private string Config(string what)
        {
            var value = _configuration[$"Telegram:{what}"];
            if (string.IsNullOrEmpty(value))
            {
                var errorMsg = $"Configuration 'Telegram:{what}' not found or empty";
                _logger.LogError(errorMsg);
                throw new Exception(errorMsg);
            }
            return value;
        }
    }
}