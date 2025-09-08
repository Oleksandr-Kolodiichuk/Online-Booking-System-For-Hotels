using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace KPZ_LAB4.ViewModels
{
    public class RoomViewModel : IValidatableObject
    {
        [Key]
        [Required]
        [StringLength(10, ErrorMessage = "Room number cannot exceed 10 digits.")]
        public string RoomNumber { get; set; } = null!;

        [Required]
        [StringLength(10, ErrorMessage = "Room type cannot exceed 10 characters.")]
        public string RoomType { get; set; } = null!;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Validate RoomNumber contains only digits
            if (!Regex.IsMatch(RoomNumber, @"^\d+$"))
            {
                yield return new ValidationResult("Room number must contain only digits.", new[] { nameof(RoomNumber) });
            }

            // Validate RoomType is one of the allowed values
            var allowedRoomTypes = new[] { "Single", "Double", "Suite" };
            if (!allowedRoomTypes.Contains(RoomType))
            {
                yield return new ValidationResult($"Room type must be one of the following: {string.Join(", ", allowedRoomTypes)}.", new[] { nameof(RoomType) });
            }
        }
    }
}