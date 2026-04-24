using ContractFlow.Domain.Exceptions;

namespace ContractFlow.Domain.Documents;

/// <summary>
/// Aggregate root for the document lifecycle, versions, approvals, and audit trail.
/// </summary>
public sealed class Document
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = null!;
    public Guid OwnerId { get; private set; }
    public Guid OrganizationId { get; private set; }
    public DocumentStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private readonly List<DocumentVersion> _versions = new();
    private readonly List<ApprovalStep> _approvalSteps = new();
    private readonly List<AuditLog> _auditLogs = new();

    public IReadOnlyCollection<DocumentVersion> Versions => _versions
        .OrderBy(v => v.VersionNumber)
        .ToList();

    public IReadOnlyCollection<ApprovalStep> ApprovalSteps => _approvalSteps
        .OrderBy(s => s.StepOrder)
        .ToList();

    public IReadOnlyCollection<AuditLog> AuditLogs => _auditLogs
        .OrderByDescending(a => a.Timestamp)
        .ToList();

    private Document()
    {
    }

    public static Document CreateDraft(string title, Guid ownerId, Guid organizationId, string initialFilePath,
        Guid actingUserId)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Document title is required.");
        }

        var document = new Document
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            OwnerId = ownerId,
            OrganizationId = organizationId,
            Status = DocumentStatus.Draft,
            CreatedAt = DateTimeOffset.UtcNow
        };

        document.AddVersion(initialFilePath, DateTimeOffset.UtcNow);
        document._auditLogs.Add(AuditLog.Create(document.Id, AuditAction.Created, actingUserId, DateTimeOffset.UtcNow));

        return document;
    }

    /// <summary>
    /// Replaces workflow with a new ordered chain and moves the document into approval.
    /// </summary>
    public void StartApproval(IReadOnlyList<(Guid ApproverId, int StepOrder)> steps, Guid actingUserId)
    {
        if (Status != DocumentStatus.Draft)
        {
            throw new DomainException("Only draft documents can enter approval.");
        }

        if (steps.Count == 0)
        {
            throw new DomainException("At least one approval step is required.");
        }

        var ordered = steps.OrderBy(s => s.StepOrder).ToList();
        for (var i = 0; i < ordered.Count; i++)
        {
            var expected = i + 1;
            if (ordered[i].StepOrder != expected)
            {
                throw new DomainException($"Approval steps must be contiguous starting at 1. Missing or duplicate order near {expected}.");
            }
        }

        _approvalSteps.Clear();
        foreach (var step in ordered)
        {
            _approvalSteps.Add(ApprovalStep.CreatePending(Id, step.ApproverId, step.StepOrder));
        }

        Status = DocumentStatus.InApproval;
        _auditLogs.Add(AuditLog.Create(Id, AuditAction.Updated, actingUserId, DateTimeOffset.UtcNow));
    }

    public void ApproveCurrentStep(Guid approverUserId, Guid stepId)
    {
        if (Status != DocumentStatus.InApproval)
        {
            throw new DomainException("Document is not awaiting approval.");
        }

        var current = GetCurrentPendingStepOrThrow();
        if (current.Id != stepId)
        {
            throw new DomainException("Only the active approval step can be approved right now.");
        }

        if (current.ApproverId != approverUserId)
        {
            throw new DomainException("Only the assigned approver can approve this step.");
        }

        current.Approve(DateTimeOffset.UtcNow);
        _auditLogs.Add(AuditLog.Create(Id, AuditAction.Approved, approverUserId, DateTimeOffset.UtcNow));

        if (_approvalSteps.All(s => s.Status == ApprovalStepStatus.Approved))
        {
            Status = DocumentStatus.Approved;
        }
    }

    public void RejectCurrentStep(Guid approverUserId, Guid stepId)
    {
        if (Status != DocumentStatus.InApproval)
        {
            throw new DomainException("Document is not awaiting approval.");
        }

        var current = GetCurrentPendingStepOrThrow();
        if (current.Id != stepId)
        {
            throw new DomainException("Only the active approval step can be rejected right now.");
        }

        if (current.ApproverId != approverUserId)
        {
            throw new DomainException("Only the assigned approver can reject this step.");
        }

        current.Reject(DateTimeOffset.UtcNow);
        Status = DocumentStatus.Rejected;
        _auditLogs.Add(AuditLog.Create(Id, AuditAction.Rejected, approverUserId, DateTimeOffset.UtcNow));
    }

    /// <summary>
    /// Appends a new immutable version. Clears any prior workflow so approval can restart.
    /// </summary>
    public void AddNewVersion(string filePath, Guid actingUserId)
    {
        if (Status == DocumentStatus.Approved)
        {
            throw new DomainException("Approved documents cannot be modified.");
        }

        if (Status == DocumentStatus.InApproval)
        {
            throw new DomainException("Finish or reject the current approval workflow before uploading a new version.");
        }

        AddVersion(filePath, DateTimeOffset.UtcNow);
        ResetWorkflowForNewVersion(actingUserId);
    }

    private void ResetWorkflowForNewVersion(Guid actingUserId)
    {
        _approvalSteps.Clear();
        Status = DocumentStatus.Draft;
        _auditLogs.Add(AuditLog.Create(Id, AuditAction.Updated, actingUserId, DateTimeOffset.UtcNow));
    }

    private void AddVersion(string filePath, DateTimeOffset createdAt)
    {
        var nextNumber = _versions.Count == 0 ? 1 : _versions.Max(v => v.VersionNumber) + 1;
        _versions.Add(DocumentVersion.Create(Id, filePath, nextNumber, createdAt));
    }

    private ApprovalStep GetCurrentPendingStepOrThrow()
    {
        foreach (var step in _approvalSteps.OrderBy(s => s.StepOrder))
        {
            if (step.Status == ApprovalStepStatus.Rejected)
            {
                throw new DomainException("This document has already been rejected.");
            }

            if (step.Status == ApprovalStepStatus.Pending)
            {
                var priorIncomplete = _approvalSteps.Any(s =>
                    s.StepOrder < step.StepOrder && s.Status != ApprovalStepStatus.Approved);

                if (priorIncomplete)
                {
                    throw new DomainException("Earlier approval steps must be completed first.");
                }

                return step;
            }
        }

        throw new DomainException("There is no pending approval step.");
    }

}
