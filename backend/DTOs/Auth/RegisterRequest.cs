using System.ComponentModel.DataAnnotations;

namespace backend.Models.DTOs;

public class RegisterRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string name { get; set; } = string.Empty;
    [Required]
    [RegularExpression(@"^[6-9][0-9]{9}$", ErrorMessage = "Please enter a valid 10-digit Indian mobile number.")]
    public string phone { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [StringLength(128)]
    public string password { get; set; } = string.Empty;
}