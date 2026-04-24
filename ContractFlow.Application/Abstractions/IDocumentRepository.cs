using ContractFlow.Domain.Documents;

namespace ContractFlow.Application.Abstractions;

public interface IDocumentRepository
{
    Task<Document?> GetAggregateAsync(Guid documentId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Document>> ListAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Document document, CancellationToken cancellationToken = default);
}
