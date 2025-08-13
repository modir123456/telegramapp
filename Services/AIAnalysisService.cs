using System.Text;
using System.Text.Json;
using TelegramNewsAnalyzer.Models;
using OpenAI_API;
using OpenAI_API.Chat;

namespace TelegramNewsAnalyzer.Services
{
    public class AIAnalysisService : IAIAnalysisService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly OpenAIAPI? _openAiClient;
        private readonly ILogger<AIAnalysisService> _logger;

        public AIAnalysisService(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<AIAnalysisService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
            
            // Initialize OpenAI client if API key is provided
            var openAiApiKey = _configuration["OpenAI:ApiKey"];
            if (!string.IsNullOrEmpty(openAiApiKey))
            {
                _openAiClient = new OpenAIAPI(openAiApiKey);
            }
        }

        public async Task<string> SummarizeTextAsync(string text, string userContext)
        {
            try
            {
                var prompt = $@"لطفاً متن زیر را در زمینه '{userContext}' خلاصه کنید. خلاصه باید فارسی، مختصر و مفید باشد:

متن: {text}

خلاصه:";

                var result = await GetAIResponseAsync(prompt);
                return result ?? GenerateFallbackSummary(text);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SummarizeTextAsync");
                return GenerateFallbackSummary(text);
            }
        }

        public async Task<string> ClassifyTopicAsync(string text)
        {
            try
            {
                var prompt = $@"متن زیر را از نظر موضوع طبقه‌بندی کنید. فقط یکی از این موضوعات را انتخاب کنید:
- اقتصاد
- سیاست
- ورزش  
- فناوری
- سلامت
- فرهنگ
- علم
- محیط زیست
- جامعه
- سایر

متن: {text}

موضوع:";

                var result = await GetAIResponseAsync(prompt);
                return ValidateTopic(result) ?? "سایر";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ClassifyTopicAsync");
                return GenerateFallbackTopic(text);
            }
        }

        public async Task<string> AnalyzeSentimentAsync(string text)
        {
            try
            {
                var prompt = $@"احساسات متن زیر را تحلیل کنید. فقط یکی از این گزینه‌ها را انتخاب کنید:
- مثبت
- منفی  
- خنثی

متن: {text}

احساسات:";

                var result = await GetAIResponseAsync(prompt);
                return ValidateSentiment(result) ?? "خنثی";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AnalyzeSentimentAsync");
                return GenerateFallbackSentiment(text);
            }
        }

        public async Task<string> GenerateChatResponseAsync(string userInput, List<Models.Message> context)
        {
            try
            {
                var contextText = BuildContextText(context);
                var prompt = $@"شما یک دستیار هوشمند تحلیلگر اخبار هستید. بر اساس پیام‌های تحلیل شده زیر، به سوال کاربر پاسخ دهید:

پیام‌های تحلیل شده:
{contextText}

سوال کاربر: {userInput}

پاسخ شما (باید فارسی، دقیق و مفصل باشد):";

                var result = await GetAIResponseAsync(prompt);
                return result ?? "متأسفانه در حال حاضر نمی‌توانم به سوال شما پاسخ دهم. لطفاً دوباره تلاش کنید.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GenerateChatResponseAsync");
                return "خطایی در پردازش درخواست شما رخ داد. لطفاً دوباره تلاش کنید.";
            }
        }

        public async Task<Models.Message> AnalyzeMessageAsync(Models.Message message, string userContext)
        {
            try
            {
                // Perform all analyses in parallel for better performance
                var summaryTask = SummarizeTextAsync(message.Text, userContext);
                var topicTask = ClassifyTopicAsync(message.Text);
                var sentimentTask = AnalyzeSentimentAsync(message.Text);
                var analysisTask = GenerateAnalysisAsync(message.Text, userContext);

                await Task.WhenAll(summaryTask, topicTask, sentimentTask, analysisTask);

                message.Summary = await summaryTask;
                message.Topic = await topicTask;
                message.Sentiment = await sentimentTask;
                message.Analysis = await analysisTask;

                return message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AnalyzeMessageAsync");
                message.Summary = GenerateFallbackSummary(message.Text);
                message.Topic = GenerateFallbackTopic(message.Text);
                message.Sentiment = GenerateFallbackSentiment(message.Text);
                message.Analysis = GenerateFallbackAnalysis(message.Text, userContext);
                return message;
            }
        }

        public async Task<string> GenerateResponseAsync(string userInput, List<Models.Message> context)
        {
            return await GenerateChatResponseAsync(userInput, context);
        }

        public async Task<List<Models.Message>> BatchAnalyzeMessagesAsync(List<Models.Message> messages, string userContext)
        {
            var analyzedMessages = new List<Models.Message>();
            
            // Process messages in batches to avoid overwhelming the AI service
            const int batchSize = 5;
            for (int i = 0; i < messages.Count; i += batchSize)
            {
                var batch = messages.Skip(i).Take(batchSize);
                var tasks = batch.Select(message => AnalyzeMessageAsync(message, userContext));
                var results = await Task.WhenAll(tasks);
                analyzedMessages.AddRange(results);
                
                // Add small delay between batches to be nice to the AI service
                if (i + batchSize < messages.Count)
                {
                    await Task.Delay(500);
                }
            }
            
            return analyzedMessages;
        }

        private async Task<string?> GetAIResponseAsync(string prompt)
        {
            // Try OpenAI first if available
            if (_openAiClient != null)
            {
                try
                {
                    var chat = _openAiClient.Chat.CreateConversation();
                    chat.AppendUserInput(prompt);
                    var response = await chat.GetResponseFromChatbotAsync();
                    return response;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "OpenAI request failed, trying Ollama");
                }
            }

            // Fallback to Ollama
            return await GetOllamaResponseAsync(prompt);
        }

        private async Task<string?> GetOllamaResponseAsync(string prompt)
        {
            try
            {
                var ollamaUrl = _configuration["Ollama:Url"] ?? "http://localhost:11434";
                var model = _configuration["Ollama:Model"] ?? "llama3.2:latest";
                
                using var httpClient = _httpClientFactory.CreateClient();
                httpClient.Timeout = TimeSpan.FromMinutes(2);

                var requestBody = new
                {
                    model = model,
                    prompt = prompt,
                    stream = false,
                    options = new
                    {
                        temperature = 0.7,
                        top_p = 0.9,
                        max_tokens = 500
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync($"{ollamaUrl}/api/generate", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<OllamaResponse>(responseJson);
                    return result?.Response;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Ollama request failed");
            }

            return null;
        }

        private async Task<string> GenerateAnalysisAsync(string text, string userContext)
        {
            try
            {
                var prompt = $@"متن زیر را در زمینه '{userContext}' تحلیل کنید. تحلیل شما باید شامل موارد زیر باشد:
1. اهمیت خبر
2. تأثیرات احتمالی
3. پیشنهادات یا نتیجه‌گیری

متن: {text}

تحلیل:";

                var result = await GetAIResponseAsync(prompt);
                return result ?? GenerateFallbackAnalysis(text, userContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GenerateAnalysisAsync");
                return GenerateFallbackAnalysis(text, userContext);
            }
        }

        private string BuildContextText(List<Models.Message> context)
        {
            if (context == null || !context.Any())
                return "هیچ پیام تحلیل شده‌ای موجود نیست.";

            var sb = new StringBuilder();
            foreach (var message in context.Take(5)) // Limit to last 5 messages
            {
                sb.AppendLine($"کانال: {message.ChannelTitle}");
                sb.AppendLine($"متن: {message.Text}");
                sb.AppendLine($"خلاصه: {message.Summary}");
                sb.AppendLine($"موضوع: {message.Topic}");
                sb.AppendLine($"تحلیل: {message.Analysis}");
                sb.AppendLine("---");
            }
            return sb.ToString();
        }

        // Validation methods
        private string? ValidateTopic(string? topic)
        {
            var validTopics = new[] { "اقتصاد", "سیاست", "ورزش", "فناوری", "سلامت", "فرهنگ", "علم", "محیط زیست", "جامعه", "سایر" };
            return validTopics.FirstOrDefault(t => topic?.Contains(t) == true);
        }

        private string? ValidateSentiment(string? sentiment)
        {
            var validSentiments = new[] { "مثبت", "منفی", "خنثی" };
            return validSentiments.FirstOrDefault(s => sentiment?.Contains(s) == true);
        }

        // Fallback methods for when AI services are not available
        private string GenerateFallbackSummary(string text)
        {
            if (text.Length <= 100) return text;
            
            var sentences = text.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            if (sentences.Length > 0)
            {
                return sentences[0].Trim() + "...";
            }
            return text.Substring(0, Math.Min(100, text.Length)) + "...";
        }

        private string GenerateFallbackTopic(string text)
        {
            var economicKeywords = new[] { "اقتصاد", "بازار", "قیمت", "تورم", "دلار", "سهام", "بانک" };
            var politicKeywords = new[] { "سیاست", "دولت", "انتخابات", "وزیر", "مجلس", "قانون" };
            var techKeywords = new[] { "فناوری", "کامپیوتر", "اینترنت", "موبایل", "نرم‌افزار", "هوش مصنوعی" };
            var healthKeywords = new[] { "سلامت", "پزشک", "بیمارستان", "دارو", "درمان", "بیماری" };
            var sportsKeywords = new[] { "ورزش", "فوتبال", "المپیک", "تیم", "بازیکن", "مربی" };

            var lowerText = text.ToLower();
            
            if (economicKeywords.Any(k => lowerText.Contains(k))) return "اقتصاد";
            if (politicKeywords.Any(k => lowerText.Contains(k))) return "سیاست";
            if (techKeywords.Any(k => lowerText.Contains(k))) return "فناوری";
            if (healthKeywords.Any(k => lowerText.Contains(k))) return "سلامت";
            if (sportsKeywords.Any(k => lowerText.Contains(k))) return "ورزش";
            
            return "سایر";
        }

        private string GenerateFallbackSentiment(string text)
        {
            var positiveKeywords = new[] { "خوب", "عالی", "موفقیت", "پیشرفت", "مثبت", "بهبود", "رشد" };
            var negativeKeywords = new[] { "بد", "ناموفق", "مشکل", "خطر", "منفی", "کاهش", "بحران" };

            var lowerText = text.ToLower();
            var positiveCount = positiveKeywords.Count(k => lowerText.Contains(k));
            var negativeCount = negativeKeywords.Count(k => lowerText.Contains(k));

            if (positiveCount > negativeCount) return "مثبت";
            if (negativeCount > positiveCount) return "منفی";
            return "خنثی";
        }

        private string GenerateFallbackAnalysis(string text, string userContext)
        {
            return $"بر اساس زمینه '{userContext}', این پیام حاوی اطلاعات مرتبطی است. " +
                   "برای تحلیل دقیق‌تر، لطفاً از سرویس‌های هوش مصنوعی استفاده کنید.";
        }

        // Data models for external APIs
        private class OllamaResponse
        {
            public string? Response { get; set; }
            public bool Done { get; set; }
        }
    }
}