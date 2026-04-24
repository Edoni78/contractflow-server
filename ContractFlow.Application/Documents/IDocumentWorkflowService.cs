namespace ContractFlow.Application.Documents;

public interface IDocumentWorkflowService
{
    Task<Guid> CreateDocumentAsync(CreateDocumentRequest request, CancellationToken cancellationToken = default);

    Task StartApprovalAsync(Guid documentId, StartApprovalRequest approval,
        CancellationToken cancellationToken = default);

    Task ApproveStepAsync(Guid documentId, ApprovalDecisionRequest request,
        CancellationToken cancellationToken = default);

    Task RejectStepAsync(Guid documentId, ApprovalDecisionRequest request,
        CancellationToken cancellationToken = default);

    Task AddNewVersionAsync(Guid documentId, AddDocumentVersionRequest request,
        CancellationToken cancellationToken = default);
}
