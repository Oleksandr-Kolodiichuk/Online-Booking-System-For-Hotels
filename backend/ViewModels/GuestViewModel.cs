using KPZ_LAB4.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace KPZ_LAB4.ViewModels
{
    public class GuestViewModel : IValidatableObject
    {
        [Key]
        [Required]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "Passport number must be exactly 8 digits.")]
        public string PassNumber { get; set; } = null!;

        [Required]
        [StringLength(50, ErrorMessage = "Firstname cannot exceed 50 characters.")]
        public string Firstname { get; set; } = null!;

        [Required]
        [StringLength(50, ErrorMessage = "Lastname cannot exceed 50 characters.")]
        public string Lastname { get; set; } = null!;

        [Required]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Phone number must be exactly 10 digits.")]
        public string PhoneNumber { get; set; } = null!;

        [Required]
        [ForeignKey("Room")]
        public string RoomNumber { get; set; } = null!;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Validate that PassNumber contains only digits
            if (!Regex.IsMatch(PassNumber, @"^\d{8}$"))
            {
                yield return new ValidationResult(
                    "Passport number must contain exactly 8 digits.", new[] { nameof(PassNumber) });
            }

            // Validate that PhoneNumber contains only digits
            if (!Regex.IsMatch(PhoneNumber, @"^\d{10}$"))
            {
                yield return new ValidationResult(
                    "Phone number must contain exactly 10 digits.", new[] { nameof(PhoneNumber) });
            }

            // Validate that Firstname contains only letters
            if (!Regex.IsMatch(Firstname, @"^[A-Za-z]+$"))
            {
                yield return new ValidationResult(
                    "Firstname must contain only letters.", new[] { nameof(Firstname) });
            }

            // Validate that Lastname contains only letters
            if (!Regex.IsMatch(Lastname, @"^[A-Za-z]+$"))
            {
                yield return new ValidationResult(
                    "Lastname must contain only letters.", new[] { nameof(Lastname) });
            }

            // Validate that the first letter of Firstname is uppercase
            if (!char.IsUpper(Firstname[0]))
            {
                yield return new ValidationResult(
                    "Firstname must start with an uppercase letter.", new[] { nameof(Firstname) });
            }

            // Validate that the first letter of Lastname is uppercase
            if (!char.IsUpper(Lastname[0]))
            {
                yield return new ValidationResult(
                    "Lastname must start with an uppercase letter.", new[] { nameof(Lastname) });
            }
        }
    }
}