
using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Dtos;

public record CreateUserDto
(
    [Required, MinLength(2), MaxLength(100)] string FirstName,
    [Required, MinLength(2), MaxLength(100)] string LastName,
    [Required, EmailAddress, MaxLength(255)] string Email,
    [MaxLength(100)] string? Department,
    [MaxLength(100)] string? Role,
    bool? Active
);
