namespace ContractFlow.Domain.Documents;

public sealed class DocumentVersion
{
    public Guid Id { get; private set; }
    public Guid DocumentId { get; private set; }
    public Document Document { get; private set; } = null!;
    public string FilePath { get; private set; } = null!;
    public int VersionNumber { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private DocumentVersion()
    {
    }

    internal static DocumentVersion Create(Guid documentId, string filePath, int versionNumber, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new Exceptions.DomainException("File path is required.");
        }

        if (versionNumber < 1)
        {
            throw new Exceptions.DomainException("Version number must be at least 1.");
        }

        return new DocumentVersion
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            FilePath = filePath.Trim(),
            VersionNumber = versionNumber,
            CreatedAt = createdAt
        };
    }
}
