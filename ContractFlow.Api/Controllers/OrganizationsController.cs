using ContractFlow.Application.Abstractions;
using ContractFlow.Application.Organizations;
using Microsoft.AspNetCore.Mvc;

namespace ContractFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrganizationsController : ControllerBase
{
    private readonly IOrganizationAdminService _admin;
    private readonly IOrganizationRepository _organizations;

    public OrganizationsController(IOrganizationAdminService admin, IOrganizationRepository organizations)
    {
        _admin = admin;
        _organizations = organizations;
    }

    /// <summary>Creates a tenant organization. Does not require X-Organization-Id.</summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateAsync([FromBody] CreateOrganizationRequest body,
        CancellationToken cancellationToken)
    {
        var id = await _admin.CreateOrganizationAsync(body, cancellationToken);
        return CreatedAtAction(nameof(GetByIdAsync), new { id }, id);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrganizationResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var organization = await _organizations.GetByIdAsync(id, cancellationToken);
        if (organization is null)
        {
            return NotFound();
        }

        return Ok(new OrganizationResponse(organization.Id, organization.Name));
    }
}

public sealed record OrganizationResponse(Guid Id, string Name);
