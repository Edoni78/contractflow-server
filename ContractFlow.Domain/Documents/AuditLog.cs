namespace ContractFlow.Domain.Documents;

public sealed class AuditLog
{
    public Guid Id { get; private set; }
    public Guid DocumentId { get; private set; }
    public Document Document { get; private set; } = null!;
    public AuditAction Action { get; private set; }
    public Guid UserId { get; private set; }
    public DateTimeOffset Timestamp { get; private set; }

    private AuditLog()
    {
    }

    internal static AuditLog Create(Guid documentId, AuditAction action, Guid userId, DateTimeOffset timestamp)
    {
        return new AuditLog
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            Action = action,
            UserId = userId,
            Timestamp = timestamp
        };
    }
}
