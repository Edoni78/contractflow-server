using ContractFlow.Application.Abstractions;
using ContractFlow.Domain.Documents;
using Microsoft.EntityFrameworkCore;

namespace ContractFlow.Infrastructure.Persistence.Repositories;

public sealed class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _context;

    public DocumentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Document?> GetAggregateAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        return await _context.Documents
            .Include("_versions")
            .Include("_approvalSteps")
            .Include("_auditLogs")
            .FirstOrDefaultAsync(d => d.Id == documentId, cancellationToken);
    }

    public async Task<IReadOnlyList<Document>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Documents
            .Include("_versions")
            .Include("_approvalSteps")
            .Include("_auditLogs")
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task AddAsync(Document document, CancellationToken cancellationToken = default)
    {
        _context.Documents.Add(document);
        return Task.CompletedTask;
    }
}
