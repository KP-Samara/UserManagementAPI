using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

public sealed class UserRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(254)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
