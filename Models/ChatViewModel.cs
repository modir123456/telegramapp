namespace TelegramNewsAnalyzer.Models
{
    public class ChatViewModel
    {
        public List<Channel> Channels { get; set; } = new();
        public List<Message> Messages { get; set; } = new();
        public List<long> SelectedChannelIds { get; set; } = new();
        public int MessageCount { get; set; } = 10;
        public string UserInput { get; set; } = string.Empty;
        public List<ChatMessage> ChatHistory { get; set; } = new();
    }

    public class ChatMessage
    {
        public string Sender { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public bool IsUser { get; set; }
    }
}