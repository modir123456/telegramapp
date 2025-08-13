namespace TelegramNewsAnalyzer.Models
{
    public class Channel
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public int? MemberCount { get; set; }
        public bool IsSelected { get; set; }
    }
}