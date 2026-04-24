namespace ContractFlow.Application.Abstractions;

/// <summary>
/// Request-scoped tenant identifier used by persistence query filters and application services.
/// </summary>
public interface IOrganizationScope
{
    Guid? OrganizationId { get; }

    void SetOrganization(Guid organizationId);
}
