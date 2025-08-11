namespace TelegramNewsAnalyzer.Models
{
    public class Message
    {
        public long Id { get; set; }
        public long ChannelId { get; set; }
        public string ChannelTitle { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Summary { get; set; } = string.Empty;
        public string Analysis { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public string Sentiment { get; set; } = string.Empty;
    }
}