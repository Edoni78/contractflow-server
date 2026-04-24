using ContractFlow.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace ContractFlow.Infrastructure.Persistence;

/// <summary>
/// Design-time factory so EF migrations can build the model without HTTP tenant resolution.
/// Set CONTRACTFLOW_CONNECTION_STRING to override the default local connection.
/// </summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("CONTRACTFLOW_CONNECTION_STRING")
                               ?? "Server=localhost;Port=3306;Database=contractflow;User=root;Password=EdonAliu2004.;";

        var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySql(connectionString, serverVersion)
            .Options;

        IOrganizationScope scope = new DesignTimeOrganizationScope();
        return new AppDbContext(options, scope);
    }

    private sealed class DesignTimeOrganizationScope : IOrganizationScope
    {
        public Guid? OrganizationId => Guid.Parse("11111111-1111-1111-1111-111111111111");

        public void SetOrganization(Guid organizationId)
        {
        }
    }
}
