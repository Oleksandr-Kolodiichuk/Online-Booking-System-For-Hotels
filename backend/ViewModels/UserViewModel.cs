using System.ComponentModel.DataAnnotations;

namespace KPZ_LAB4.ViewModels
{
    public class UserViewModel
    {
        [Required]
        [StringLength(50, ErrorMessage = "Login cannot exceed 50 characters.")]
        public string Login { get; set; } = null!;

        [Required]
        [StringLength(50, ErrorMessage = "Password cannot exceed 50 characters.")]
        public string Password { get; set; } = null!;
    }
}