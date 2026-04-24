using System.ComponentModel.DataAnnotations;

namespace ContractFlow.Application.Organizations;

public sealed class CreateOrganizationRequest
{
    [Required]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;
}
