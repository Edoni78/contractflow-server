using ContractFlow.Application.Abstractions;
using ContractFlow.Application.Documents;
using ContractFlow.Domain.Documents;
using Microsoft.AspNetCore.Mvc;

namespace ContractFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DocumentsController : ControllerBase
{
    private readonly IDocumentWorkflowService _workflow;
    private readonly IDocumentRepository _documents;

    public DocumentsController(IDocumentWorkflowService workflow, IDocumentRepository documents)
    {
        _workflow = workflow;
        _documents = documents;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DocumentSummaryResponse>>> ListAsync(CancellationToken cancellationToken)
    {
        var documents = await _documents.ListAsync(cancellationToken);
        var response = documents.Select(d => new DocumentSummaryResponse(
            d.Id,
            d.Title,
            d.Status.ToString(),
            d.CreatedAt,
            d.Versions.Count == 0 ? 0 : d.Versions.Max(v => v.VersionNumber))).ToList();

        return Ok(response);
    }

    [HttpGet("{documentId:guid}")]
    public async Task<ActionResult<DocumentDetailResponse>> GetAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var document = await _documents.GetAggregateAsync(documentId, cancellationToken);
        if (document is null)
        {
            return NotFound();
        }

        return Ok(MapDetail(document));
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateAsync([FromBody] CreateDocumentRequest body,
        CancellationToken cancellationToken)
    {
        var id = await _workflow.CreateDocumentAsync(body, cancellationToken);
        return CreatedAtAction(nameof(GetAsync), new { documentId = id }, id);
    }

    [HttpPost("{documentId:guid}/approval")]
    public async Task<IActionResult> StartApprovalAsync(Guid documentId, [FromBody] StartApprovalRequest body,
        CancellationToken cancellationToken)
    {
        await _workflow.StartApprovalAsync(documentId, body, cancellationToken);
        return NoContent();
    }

    [HttpPost("{documentId:guid}/approve")]
    public async Task<IActionResult> ApproveAsync(Guid documentId, [FromBody] ApprovalDecisionRequest body,
        CancellationToken cancellationToken)
    {
        await _workflow.ApproveStepAsync(documentId, body, cancellationToken);
        return NoContent();
    }

    [HttpPost("{documentId:guid}/reject")]
    public async Task<IActionResult> RejectAsync(Guid documentId, [FromBody] ApprovalDecisionRequest body,
        CancellationToken cancellationToken)
    {
        await _workflow.RejectStepAsync(documentId, body, cancellationToken);
        return NoContent();
    }

    [HttpPost("{documentId:guid}/versions")]
    public async Task<IActionResult> AddVersionAsync(Guid documentId, [FromBody] AddDocumentVersionRequest body,
        CancellationToken cancellationToken)
    {
        await _workflow.AddNewVersionAsync(documentId, body, cancellationToken);
        return NoContent();
    }

    private static DocumentDetailResponse MapDetail(Document document)
    {
        return new DocumentDetailResponse(
            document.Id,
            document.Title,
            document.OwnerId,
            document.OrganizationId,
            document.Status.ToString(),
            document.CreatedAt,
            document.Versions
                .OrderBy(v => v.VersionNumber)
                .Select(v => new DocumentVersionResponse(v.Id, v.VersionNumber, v.FilePath, v.CreatedAt))
                .ToList(),
            document.ApprovalSteps
                .OrderBy(s => s.StepOrder)
                .Select(s => new ApprovalStepResponse(s.Id, s.ApproverId, s.StepOrder, s.Status.ToString(), s.ApprovedAt))
                .ToList(),
            document.AuditLogs
                .OrderByDescending(a => a.Timestamp)
                .Select(a => new AuditLogResponse(a.Id, a.Action.ToString(), a.UserId, a.Timestamp))
                .ToList());
    }
}

public sealed record DocumentSummaryResponse(Guid Id, string Title, string Status, DateTimeOffset CreatedAt,
    int LatestVersionNumber);

public sealed record DocumentDetailResponse(Guid Id, string Title, Guid OwnerId, Guid OrganizationId, string Status,
    DateTimeOffset CreatedAt, IReadOnlyList<DocumentVersionResponse> Versions,
    IReadOnlyList<ApprovalStepResponse> ApprovalSteps, IReadOnlyList<AuditLogResponse> AuditLogs);

public sealed record DocumentVersionResponse(Guid Id, int VersionNumber, string FilePath, DateTimeOffset CreatedAt);

public sealed record ApprovalStepResponse(Guid Id, Guid ApproverId, int StepOrder, string Status,
    DateTimeOffset? ApprovedAt);

public sealed record AuditLogResponse(Guid Id, string Action, Guid UserId, DateTimeOffset Timestamp);
