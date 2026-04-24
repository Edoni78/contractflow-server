namespace ContractFlow.Domain.Organizations;

public sealed class Organization
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;

    private Organization()
    {
    }

    public static Organization Create(string name, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new Exceptions.DomainException("Organization name is required.");
        }

        return new Organization
        {
            Id = id ?? Guid.NewGuid(),
            Name = name.Trim()
        };
    }
}
