using System.ComponentModel.DataAnnotations;

namespace ContractFlow.Application.Documents;

public sealed class StartApprovalStepRequest
{
    [Required]
    public Guid ApproverId { get; set; }

    [Range(1, int.MaxValue)]
    public int StepOrder { get; set; }
}

public sealed class StartApprovalRequest
{
    [Required]
    public Guid ActingUserId { get; set; }

    [Required]
    [MinLength(1)]
    public List<StartApprovalStepRequest> Steps { get; set; } = new();
}

public sealed class CreateDocumentRequest
{
    [Required]
    public Guid OrganizationId { get; set; }

    [Required]
    public Guid OwnerUserId { get; set; }

    [Required]
    [MinLength(1)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string InitialFilePath { get; set; } = string.Empty;
}

public sealed class AddDocumentVersionRequest
{
    [Required]
    public Guid OrganizationId { get; set; }

    [Required]
    public Guid ActingUserId { get; set; }

    [Required]
    [MinLength(1)]
    public string FilePath { get; set; } = string.Empty;
}

public sealed class ApprovalDecisionRequest
{
    [Required]
    public Guid OrganizationId { get; set; }

    [Required]
    public Guid ApproverUserId { get; set; }

    [Required]
    public Guid StepId { get; set; }
}
