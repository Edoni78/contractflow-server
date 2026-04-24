namespace ContractFlow.Domain.Documents;

public sealed class ApprovalStep
{
    public Guid Id { get; private set; }
    public Guid DocumentId { get; private set; }
    public Document Document { get; private set; } = null!;
    public Guid ApproverId { get; private set; }
    public int StepOrder { get; private set; }
    public ApprovalStepStatus Status { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }

    private ApprovalStep()
    {
    }

    internal static ApprovalStep CreatePending(Guid documentId, Guid approverId, int stepOrder)
    {
        if (stepOrder < 1)
        {
            throw new Exceptions.DomainException("Step order must start at 1.");
        }

        return new ApprovalStep
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            ApproverId = approverId,
            StepOrder = stepOrder,
            Status = ApprovalStepStatus.Pending,
            ApprovedAt = null
        };
    }

    internal void Approve(DateTimeOffset at)
    {
        Status = ApprovalStepStatus.Approved;
        ApprovedAt = at;
    }

    internal void Reject(DateTimeOffset at)
    {
        Status = ApprovalStepStatus.Rejected;
        ApprovedAt = at;
    }
}
