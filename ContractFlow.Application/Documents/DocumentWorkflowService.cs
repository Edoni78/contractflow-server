using ContractFlow.Application.Abstractions;
using ContractFlow.Domain.Documents;
using ContractFlow.Domain.Exceptions;

namespace ContractFlow.Application.Documents;

public sealed class DocumentWorkflowService : IDocumentWorkflowService
{
    private readonly IDocumentRepository _documents;
    private readonly IUserRepository _users;
    private readonly IOrganizationRepository _organizations;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrganizationScope _tenantScope;

    public DocumentWorkflowService(
        IDocumentRepository documents,
        IUserRepository users,
        IOrganizationRepository organizations,
        IUnitOfWork unitOfWork,
        IOrganizationScope tenantScope)
    {
        _documents = documents;
        _users = users;
        _organizations = organizations;
        _unitOfWork = unitOfWork;
        _tenantScope = tenantScope;
    }

    public async Task<Guid> CreateDocumentAsync(CreateDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureTenant(request.OrganizationId);
        await EnsureOrganizationExistsAsync(request.OrganizationId, cancellationToken);
        await EnsureUserBelongsToOrganizationAsync(request.OwnerUserId, request.OrganizationId, cancellationToken);

        var document = Document.CreateDraft(request.Title, request.OwnerUserId, request.OrganizationId,
            request.InitialFilePath, request.OwnerUserId);

        await _documents.AddAsync(document, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return document.Id;
    }

    public async Task StartApprovalAsync(Guid documentId, StartApprovalRequest approval,
        CancellationToken cancellationToken = default)
    {
        var document = await RequireDocumentAsync(documentId, cancellationToken);
        EnsureTenant(document.OrganizationId);
        await EnsureUserBelongsToOrganizationAsync(approval.ActingUserId, document.OrganizationId, cancellationToken);

        foreach (var step in approval.Steps)
        {
            await EnsureUserBelongsToOrganizationAsync(step.ApproverId, document.OrganizationId, cancellationToken);
        }

        document.StartApproval(approval.Steps.Select(s => (s.ApproverId, s.StepOrder)).ToList(), approval.ActingUserId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ApproveStepAsync(Guid documentId, ApprovalDecisionRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureTenant(request.OrganizationId);
        var document = await RequireDocumentAsync(documentId, cancellationToken);
        EnsureDocumentTenant(document, request.OrganizationId);

        await EnsureUserBelongsToOrganizationAsync(request.ApproverUserId, request.OrganizationId,
            cancellationToken);

        document.ApproveCurrentStep(request.ApproverUserId, request.StepId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RejectStepAsync(Guid documentId, ApprovalDecisionRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureTenant(request.OrganizationId);
        var document = await RequireDocumentAsync(documentId, cancellationToken);
        EnsureDocumentTenant(document, request.OrganizationId);

        await EnsureUserBelongsToOrganizationAsync(request.ApproverUserId, request.OrganizationId,
            cancellationToken);

        document.RejectCurrentStep(request.ApproverUserId, request.StepId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task AddNewVersionAsync(Guid documentId, AddDocumentVersionRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureTenant(request.OrganizationId);
        var document = await RequireDocumentAsync(documentId, cancellationToken);
        EnsureDocumentTenant(document, request.OrganizationId);

        await EnsureUserBelongsToOrganizationAsync(request.ActingUserId, request.OrganizationId, cancellationToken);

        document.AddNewVersion(request.FilePath, request.ActingUserId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Document> RequireDocumentAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var document = await _documents.GetAggregateAsync(documentId, cancellationToken);
        if (document is null)
        {
            throw new DomainException("Document was not found.");
        }

        return document;
    }

    private void EnsureTenant(Guid organizationId)
    {
        if (_tenantScope.OrganizationId != organizationId)
        {
            throw new DomainException("Organization scope does not match the requested resource.");
        }
    }

    private static void EnsureDocumentTenant(Document document, Guid organizationId)
    {
        if (document.OrganizationId != organizationId)
        {
            throw new DomainException("Document belongs to a different organization.");
        }
    }

    private async Task EnsureUserBelongsToOrganizationAsync(Guid userId, Guid organizationId,
        CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null || user.OrganizationId != organizationId)
        {
            throw new DomainException("User is not part of this organization.");
        }
    }

    private async Task EnsureOrganizationExistsAsync(Guid organizationId, CancellationToken cancellationToken)
    {
        var organization = await _organizations.GetByIdAsync(organizationId, cancellationToken);
        if (organization is null)
        {
            throw new DomainException("Organization was not found.");
        }
    }
}
