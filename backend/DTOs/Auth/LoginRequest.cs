using System.ComponentModel.DataAnnotations;

namespace backend.Models.DTOs;

public class LoginRequest
{
    [Required]
    [Phone]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
}