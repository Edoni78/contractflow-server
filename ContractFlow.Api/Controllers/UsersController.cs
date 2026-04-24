using ContractFlow.Application.Abstractions;
using ContractFlow.Application.Organizations;
using Microsoft.AspNetCore.Mvc;

namespace ContractFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController : ControllerBase
{
    private readonly IOrganizationAdminService _admin;
    private readonly IUserRepository _users;

    public UsersController(IOrganizationAdminService admin, IUserRepository users)
    {
        _admin = admin;
        _users = users;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        return Ok(new UserResponse(user.Id, user.Name, user.Email, user.Role.ToString(), user.OrganizationId));
    }

    /// <summary>Creates a user in the organization from the X-Organization-Id header.</summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateAsync([FromBody] CreateUserRequest body,
        CancellationToken cancellationToken)
    {
        var id = await _admin.CreateUserAsync(body, cancellationToken);
        return CreatedAtAction(nameof(GetByIdAsync), new { id }, id);
    }
}

public sealed record UserResponse(Guid Id, string Name, string Email, string Role, Guid OrganizationId);
