using System.ComponentModel.DataAnnotations;

namespace DriveNow.Models;

/// <summary>Form model for the login page; Data Annotations drive the validation messages.</summary>
public class LoginModel
{
    // Username must be present and at most 50 characters.
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
    public string Username { get; set; } = string.Empty;

    // Password must be present and between 6 and 100 characters.
    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    public string Password { get; set; } = string.Empty;
}
