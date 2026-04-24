using ContractFlow.Application.Abstractions;

namespace ContractFlow.Infrastructure.MultiTenancy;

public sealed class OrganizationScope : IOrganizationScope
{
    private Guid? _organizationId;

    public Guid? OrganizationId => _organizationId;

    public void SetOrganization(Guid organizationId)
    {
        _organizationId = organizationId;
    }
}
