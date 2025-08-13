using Microsoft.AspNetCore.Mvc;
using TelegramNewsAnalyzer.Services;
using TelegramNewsAnalyzer.Models;
using Microsoft.AspNetCore.Http;

namespace TelegramNewsAnalyzer.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITelegramService _telegramService;
        private readonly IAIAnalysisService _aiService;

        public HomeController(ITelegramService telegramService, IAIAnalysisService aiService)
        {
            _telegramService = telegramService;
            _aiService = aiService;
        }

        public IActionResult Index()
        {
            var phoneNumber = HttpContext.Session.GetString("PhoneNumber");
            if (!string.IsNullOrEmpty(phoneNumber))
            {
                return RedirectToAction("Chat");
            }
            
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> SendCode(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var success = await _telegramService.SendVerificationCodeAsync(model.PhoneNumber);
            if (success)
            {
                model.IsCodeSent = true;
                model.ErrorMessage = null;
                HttpContext.Session.SetString("PhoneNumber", model.PhoneNumber);
            }
            else
            {
                model.ErrorMessage = "خطا در ارسال کد تایید. لطفاً دوباره تلاش کنید.";
            }

            return View("Index", model);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyCode(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var phoneNumber = HttpContext.Session.GetString("PhoneNumber");
            if (string.IsNullOrEmpty(phoneNumber))
            {
                return RedirectToAction("Index");
            }

            var success = await _telegramService.VerifyCodeAsync(phoneNumber, model.VerificationCode);
            if (success)
            {
                return RedirectToAction("Chat");
            }
            else
            {
                model.PhoneNumber = phoneNumber;
                model.IsCodeSent = true;
                model.ErrorMessage = "کد تایید اشتباه است. لطفاً دوباره تلاش کنید.";
                return View("Index", model);
            }
        }

        public async Task<IActionResult> Chat()
        {
            var phoneNumber = HttpContext.Session.GetString("PhoneNumber");
            if (string.IsNullOrEmpty(phoneNumber))
            {
                return RedirectToAction("Index");
            }

            var isAuthenticated = await _telegramService.IsUserAuthenticatedAsync(phoneNumber);
            if (!isAuthenticated)
            {
                return RedirectToAction("Index");
            }

            var channels = await _telegramService.GetUserChannelsAsync(phoneNumber);
            var viewModel = new ChatViewModel
            {
                Channels = channels,
                MessageCount = 10
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Logout()
        {
            var phoneNumber = HttpContext.Session.GetString("PhoneNumber");
            if (!string.IsNullOrEmpty(phoneNumber))
            {
                await _telegramService.LogoutAsync(phoneNumber);
                HttpContext.Session.Clear();
            }

            return RedirectToAction("Index");
        }

        // Health check endpoint
        [HttpGet("/health")]
        public IActionResult Health()
        {
            return Ok(new
            {
                status = "Healthy",
                timestamp = DateTime.UtcNow,
                version = "2.0.0",
                services = new
                {
                    telegram = "Available",
                    ai = "Available",
                    session = "Available"
                }
            });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}