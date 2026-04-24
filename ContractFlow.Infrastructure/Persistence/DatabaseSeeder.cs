using ContractFlow.Application.Abstractions;
using ContractFlow.Application.Development;
using ContractFlow.Domain.Organizations;
using ContractFlow.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ContractFlow.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext context, ILogger logger, CancellationToken cancellationToken)
    {
        await context.Database.MigrateAsync(cancellationToken);

        if (await context.Organizations.AnyAsync(o => o.Id == SampleTenantIds.OrganizationId, cancellationToken))
        {
            return;
        }

        var organization = Organization.Create("Acme Corporation", SampleTenantIds.OrganizationId);
        context.Organizations.Add(organization);
        await context.SaveChangesAsync(cancellationToken);

        var users = new[]
        {
            User.Create("Avery Admin", "admin@acme.test", UserRole.Admin, organization.Id, SampleTenantIds.AdminUserId),
            User.Create("Erin Employee", "employee@acme.test", UserRole.Employee, organization.Id,
                SampleTenantIds.EmployeeUserId),
            User.Create("Morgan Manager", "manager@acme.test", UserRole.Approver, organization.Id,
                SampleTenantIds.ManagerApproverUserId),
            User.Create("Logan Legal", "legal@acme.test", UserRole.Approver, organization.Id,
                SampleTenantIds.LegalApproverUserId),
            User.Create("Casey CEO", "ceo@acme.test", UserRole.Approver, organization.Id, SampleTenantIds.CeoApproverUserId)
        };

        foreach (var user in users)
        {
            context.Users.Add(user);
        }

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeded sample organization {OrganizationId}", organization.Id);
        foreach (var user in users)
        {
            logger.LogInformation("Seeded user {UserId} ({Email})", user.Id, user.Email);
        }

        logger.LogInformation(
            "Send HTTP header {Header} with organization id {OrganizationId} (or use Development headerless default).",
            TenantHttp.OrganizationHeaderName,
            SampleTenantIds.OrganizationId);
        logger.LogInformation(
            "Sample user ids — Admin: {Admin}, Employee: {Employee}, Manager: {Manager}, Legal: {Legal}, CEO: {Ceo}",
            SampleTenantIds.AdminUserId,
            SampleTenantIds.EmployeeUserId,
            SampleTenantIds.ManagerApproverUserId,
            SampleTenantIds.LegalApproverUserId,
            SampleTenantIds.CeoApproverUserId);
    }
}
