namespace TelegramNewsAnalyzer.Models
{
    public class User
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string SessionId { get; set; } = string.Empty;
        public DateTime LoginTime { get; set; }
        public bool IsAuthenticated { get; set; }
    }
}