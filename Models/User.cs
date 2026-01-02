
using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

public record User
{
    public Guid Id { get; init; } = Guid.NewGuid();

    [Required, MinLength(2), MaxLength(100)]
    [RegularExpression(@"^[\p{L}][\p{L}\p{M}\p{Pd}\p{Zs}']+$",
        ErrorMessage = "Name must start with a letter and contain letters, spaces, hyphens or apostrophes.")]
    public string FirstName { get; set; } = default!;

    [Required, MinLength(2), MaxLength(100)]
    [RegularExpression(@"^[\p{L}][\p{L}\p{M}\p{Pd}\p{Zs}']+$",
        ErrorMessage = "Name must start with a letter and contain letters, spaces, hyphens or apostrophes.")]
    public string LastName { get; set; } = default!;

    [Required, EmailAddress, MaxLength(255)]
    public string Email { get; set; } = default!;

    [MaxLength(100)]
    public string Department { get; set; } = "General";

    [MaxLength(100)]
    public string Role { get; set; } = "Employee";

    public bool Active { get; set; } = true;
}
