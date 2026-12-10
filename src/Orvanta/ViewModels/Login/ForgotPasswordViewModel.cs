
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Login
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
