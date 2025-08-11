using System.ComponentModel.DataAnnotations;

namespace TelegramNewsAnalyzer.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "شماره تلفن الزامی است")]
        [Phone(ErrorMessage = "فرمت شماره تلفن صحیح نیست")]
        [Display(Name = "شماره تلفن")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "کد تایید الزامی است")]
        [Display(Name = "کد تایید")]
        public string VerificationCode { get; set; } = string.Empty;

        public bool IsCodeSent { get; set; }
        public string? ErrorMessage { get; set; }
    }
}