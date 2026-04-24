using ContractFlow.Application.Abstractions;
using ContractFlow.Domain.Documents;
using ContractFlow.Domain.Organizations;
using ContractFlow.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace ContractFlow.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext, IUnitOfWork
{
    private readonly IOrganizationScope _organizationScope;

    public AppDbContext(DbContextOptions<AppDbContext> options, IOrganizationScope organizationScope)
        : base(options)
    {
        _organizationScope = organizationScope;
    }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<DocumentVersion> DocumentVersions => Set<DocumentVersion>();
    public DbSet<ApprovalStep> ApprovalSteps => Set<ApprovalStep>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<User>().HasQueryFilter(user =>
            _organizationScope.OrganizationId != null &&
            user.OrganizationId == _organizationScope.OrganizationId);

        modelBuilder.Entity<Document>().HasQueryFilter(document =>
            _organizationScope.OrganizationId != null &&
            document.OrganizationId == _organizationScope.OrganizationId);

        modelBuilder.Entity<DocumentVersion>().HasQueryFilter(version =>
            _organizationScope.OrganizationId != null &&
            version.Document.OrganizationId == _organizationScope.OrganizationId);

        modelBuilder.Entity<ApprovalStep>().HasQueryFilter(step =>
            _organizationScope.OrganizationId != null &&
            step.Document.OrganizationId == _organizationScope.OrganizationId);

        modelBuilder.Entity<AuditLog>().HasQueryFilter(log =>
            _organizationScope.OrganizationId != null &&
            log.Document.OrganizationId == _organizationScope.OrganizationId);
    }
}
