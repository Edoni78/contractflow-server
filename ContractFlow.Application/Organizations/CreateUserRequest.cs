using System.ComponentModel.DataAnnotations;
using ContractFlow.Domain.Users;

namespace ContractFlow.Application.Organizations;

public sealed class CreateUserRequest
{
    [Required]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; }
}
