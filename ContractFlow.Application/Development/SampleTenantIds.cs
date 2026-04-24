namespace ContractFlow.Application.Development;

/// <summary>
/// Stable identifiers for the first seeded organization and users (empty database only).
/// Use these in Swagger/cURL and match <see cref="TenantHttp.OrganizationHeaderName"/> when not using the Development headerless fallback.
/// </summary>
public static class SampleTenantIds
{
    public static readonly Guid OrganizationId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static readonly Guid AdminUserId = Guid.Parse("11111111-1111-1111-1111-111111111112");
    public static readonly Guid EmployeeUserId = Guid.Parse("11111111-1111-1111-1111-111111111113");
    public static readonly Guid ManagerApproverUserId = Guid.Parse("11111111-1111-1111-1111-111111111114");
    public static readonly Guid LegalApproverUserId = Guid.Parse("11111111-1111-1111-1111-111111111115");
    public static readonly Guid CeoApproverUserId = Guid.Parse("11111111-1111-1111-1111-111111111116");
}
