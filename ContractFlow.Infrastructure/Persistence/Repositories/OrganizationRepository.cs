using ContractFlow.Application.Abstractions;
using ContractFlow.Domain.Organizations;
using Microsoft.EntityFrameworkCore;

namespace ContractFlow.Infrastructure.Persistence.Repositories;

public sealed class OrganizationRepository : IOrganizationRepository
{
    private readonly AppDbContext _context;

    public OrganizationRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Organization?> GetByIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        return _context.Organizations.FirstOrDefaultAsync(o => o.Id == organizationId, cancellationToken);
    }

    public Task AddAsync(Organization organization, CancellationToken cancellationToken = default)
    {
        _context.Organizations.Add(organization);
        return Task.CompletedTask;
    }
}
