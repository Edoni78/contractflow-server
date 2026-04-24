using ContractFlow.Domain.Exceptions;
using ContractFlow.Domain.Organizations;

namespace ContractFlow.Domain.Users;

public sealed class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public Guid OrganizationId { get; private set; }
    public Organization Organization { get; private set; } = null!;

    private User()
    {
    }

    public static User Create(string name, string email, UserRole role, Guid organizationId, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("User name is required.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("User email is required.");
        }

        return new User
        {
            Id = id ?? Guid.NewGuid(),
            Name = name.Trim(),
            Email = email.Trim(),
            Role = role,
            OrganizationId = organizationId
        };
    }
}
