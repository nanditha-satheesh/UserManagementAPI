using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

/// <summary>
/// Represents a User entity in the system.
/// This model includes validation attributes to ensure data integrity.
/// </summary>
public class User
{
    /// <summary>
    /// Unique identifier for the user.
    /// Auto-generated when a user is created.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Full name of the user.
    /// Required field with a maximum length of 100 characters.
    /// </summary>
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Email address of the user.
    /// Must be in valid email format and is required.
    /// </summary>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Age of the user.
    /// Must be between 1 and 150 years.
    /// </summary>
    [Required(ErrorMessage = "Age is required")]
    [Range(1, 150, ErrorMessage = "Age must be between 1 and 150")]
    public int Age { get; set; }
}
