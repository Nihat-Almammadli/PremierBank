using System.ComponentModel.DataAnnotations;

namespace PremierBank.ViewModels.Auth
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Username is required")]
        [MaxLength(100)]
        [RegularExpression(@"^[a-zA-Z0-9._\-]+$", ErrorMessage = "Username may only contain letters, numbers, dots, dashes, and underscores")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Transaction PIN is required")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "PIN must be exactly 4 digits")]
        public string TransactionPin { get; set; } = string.Empty;
    }
}
