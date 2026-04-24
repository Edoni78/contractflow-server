using ContractFlow.Application.Organizations;

namespace ContractFlow.Application.Abstractions;

public interface IOrganizationAdminService
{
    Task<Guid> CreateOrganizationAsync(CreateOrganizationRequest request, CancellationToken cancellationToken = default);

    Task<Guid> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
}
