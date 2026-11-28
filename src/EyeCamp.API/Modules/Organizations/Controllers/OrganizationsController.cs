using EyeCamp.Application.Modules.Organizations.DTOs;
using EyeCamp.Application.Modules.Organizations.Services;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Organizations.Controllers;

[ApiController]
[Route("api/v1/organizations")]
public sealed class OrganizationsController(OrganizationService organizationService)
    : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<OrganizationResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrganizationResponse>> Create(
        CreateOrganizationRequest request,
        CancellationToken cancellationToken
    )
    {
        var organization = await organizationService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), organization);
    }

    [HttpGet]
    [ProducesResponseType<OrganizationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrganizationResponse>> Get(
        CancellationToken cancellationToken
    ) => Ok(await organizationService.GetAsync(cancellationToken));

    [HttpPut("{id:guid}")]
    [ProducesResponseType<OrganizationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrganizationResponse>> Update(
        Guid id,
        UpdateOrganizationRequest request,
        CancellationToken cancellationToken
    ) => Ok(await organizationService.UpdateAsync(id, request, cancellationToken));
}
