using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Tokenizers;
using TelegramNewsAnalyzer.Models;
using System.Text;

namespace TelegramNewsAnalyzer.Services
{
    public class AIAnalysisService : IAIAnalysisService
    {
        private readonly MLContext _mlContext;
        private readonly Tokenizer _tokenizer;

        public AIAnalysisService()
        {
            _mlContext = new MLContext(seed: 42);
            _tokenizer = new Tokenizer();
        }

        public async Task<Message> AnalyzeMessageAsync(Message message, string userContext)
        {
            try
            {
                var analysis = await Task.Run(() =>
                {
                    var summary = GenerateSummary(message.Text);
                    var topic = ClassifyTopic(message.Text);
                    var analysis = GenerateAnalysis(message.Text, userContext);

                    return new Message
                    {
                        Id = message.Id,
                        ChannelId = message.ChannelId,
                        ChannelTitle = message.ChannelTitle,
                        Text = message.Text,
                        Date = message.Date,
                        Summary = summary,
                        Topic = topic,
                        Analysis = analysis
                    };
                });

                return analysis;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error analyzing message: {ex.Message}");
                return message;
            }
        }

        public async Task<string> GenerateResponseAsync(string userInput, List<Message> context)
        {
            try
            {
                var response = await Task.Run(() =>
                {
                    var contextSummary = string.Join(" ", context.Take(5).Select(m => m.Summary));
                    var prompt = $"User Context: {contextSummary}\nUser Question: {userInput}\nResponse:";
                    
                    return GenerateSimpleResponse(prompt);
                });

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating response: {ex.Message}");
                return "متأسفانه در حال حاضر قادر به پاسخگویی نیستم.";
            }
        }

        public async Task<List<Message>> BatchAnalyzeMessagesAsync(List<Message> messages, string userContext)
        {
            var analyzedMessages = new List<Message>();
            
            foreach (var message in messages)
            {
                var analyzed = await AnalyzeMessageAsync(message, userContext);
                analyzedMessages.Add(analyzed);
            }
            
            return analyzedMessages;
        }

        private string GenerateSummary(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length < 50)
                return text;

            var sentences = text.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            var summary = string.Join(". ", sentences.Take(2));
            
            if (summary.Length > 200)
                summary = summary.Substring(0, 200) + "...";
                
            return summary;
        }

        private string ClassifyTopic(string text)
        {
            var lowerText = text.ToLower();
            
            if (lowerText.Contains("سیاست") || lowerText.Contains("سیاسی"))
                return "سیاست";
            if (lowerText.Contains("اقتصاد") || lowerText.Contains("اقتصادی"))
                return "اقتصاد";
            if (lowerText.Contains("ورزش") || lowerText.Contains("فوتبال"))
                return "ورزش";
            if (lowerText.Contains("فرهنگ") || lowerText.Contains("هنر"))
                return "فرهنگ و هنر";
            if (lowerText.Contains("علم") || lowerText.Contains("تکنولوژی"))
                return "علم و تکنولوژی";
            if (lowerText.Contains("سلامت") || lowerText.Contains("پزشکی"))
                return "سلامت و پزشکی";
            
            return "عمومی";
        }

        private string GenerateAnalysis(string text, string userContext)
        {
            var topic = ClassifyTopic(text);
            var sentiment = AnalyzeSentiment(text);
            
            var analysis = $"موضوع: {topic}\n";
            analysis += $"احساس: {sentiment}\n";
            
            if (!string.IsNullOrEmpty(userContext))
            {
                analysis += $"تحلیل: این خبر با توجه به زمینه مورد نظر شما {userContext} قابل توجه است.";
            }
            
            return analysis;
        }

        private string AnalyzeSentiment(string text)
        {
            var positiveWords = new[] { "خوب", "عالی", "مثبت", "موفق", "پیشرفت", "بهبود" };
            var negativeWords = new[] { "بد", "منفی", "مشکل", "شکست", "افت", "کاهش" };
            
            var lowerText = text.ToLower();
            var positiveCount = positiveWords.Count(w => lowerText.Contains(w));
            var negativeCount = negativeWords.Count(w => lowerText.Contains(w));
            
            if (positiveCount > negativeCount)
                return "مثبت";
            if (negativeCount > positiveCount)
                return "منفی";
            
            return "خنثی";
        }

        private string GenerateSimpleResponse(string prompt)
        {
            var responses = new[]
            {
                "بر اساس اطلاعات موجود، این موضوع از اهمیت بالایی برخوردار است.",
                "تحلیل من نشان می‌دهد که این خبر تأثیر قابل توجهی خواهد داشت.",
                "با توجه به زمینه مورد نظر شما، این اطلاعات بسیار مفید است.",
                "این خبر نیاز به بررسی دقیق‌تری دارد.",
                "بر اساس الگوهای موجود، این روند ادامه خواهد یافت."
            };
            
            var random = new Random();
            return responses[random.Next(responses.Length)];
        }
    }
}