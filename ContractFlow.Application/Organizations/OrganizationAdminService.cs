using ContractFlow.Application.Abstractions;
using ContractFlow.Domain.Exceptions;
using ContractFlow.Domain.Organizations;
using ContractFlow.Domain.Users;

namespace ContractFlow.Application.Organizations;

public sealed class OrganizationAdminService : IOrganizationAdminService
{
    private readonly IOrganizationRepository _organizations;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrganizationScope _tenantScope;

    public OrganizationAdminService(
        IOrganizationRepository organizations,
        IUserRepository users,
        IUnitOfWork unitOfWork,
        IOrganizationScope tenantScope)
    {
        _organizations = organizations;
        _users = users;
        _unitOfWork = unitOfWork;
        _tenantScope = tenantScope;
    }

    public async Task<Guid> CreateOrganizationAsync(CreateOrganizationRequest request,
        CancellationToken cancellationToken = default)
    {
        var organization = Organization.Create(request.Name);
        await _organizations.AddAsync(organization, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return organization.Id;
    }

    public async Task<Guid> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var organizationId = _tenantScope.OrganizationId
                             ?? throw new DomainException("Organization scope is required to create a user.");

        var organization = await _organizations.GetByIdAsync(organizationId, cancellationToken);
        if (organization is null)
        {
            throw new DomainException("Organization was not found.");
        }

        var user = User.Create(request.Name, request.Email, request.Role, organization.Id);
        await _users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
