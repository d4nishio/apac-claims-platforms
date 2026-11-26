using ClaimsPlatform.Api.Claims.Dtos;
using ClaimsPlatform.Api.Policies;
using Microsoft.AspNetCore.Mvc;

namespace ClaimsPlatform.Api.Claims;

[ApiController]
[Route("api/claims")]
public sealed class ClaimsController(ClaimService claimService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ClaimResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClaimResponse>> Create(
        CreateClaimRequest request,
        CancellationToken cancellationToken)
    {
        var claim = await claimService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = claim.Id }, claim);
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ClaimResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<ClaimResponse>>> GetAll(
        [FromQuery] ClaimStatus? status,
        [FromQuery] string? marketCode,
        [FromQuery] LineOfBusiness? lineOfBusiness,
        [FromQuery] string? assignedOfficer,
        CancellationToken cancellationToken)
    {
        var claims = await claimService.GetAllAsync(status, marketCode, lineOfBusiness, assignedOfficer, cancellationToken);
        return Ok(claims);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ClaimResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClaimResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var claim = await claimService.GetByIdAsync(id, cancellationToken);
        return Ok(claim);
    }

    [HttpPost("{id:guid}/request-info")]
    [ProducesResponseType<ClaimResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClaimResponse>> RequestInfo(
        Guid id,
        RequestInfoRequest request,
        CancellationToken cancellationToken)
    {
        var claim = await claimService.RequestInfoAsync(id, request, cancellationToken);
        return Ok(claim);
    }

    [HttpPost("{id:guid}/provide-info")]
    [ProducesResponseType<ClaimResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClaimResponse>> ProvideInfo(
        Guid id,
        ProvideInfoRequest request,
        CancellationToken cancellationToken)
    {
        var claim = await claimService.ProvideInfoAsync(id, request, cancellationToken);
        return Ok(claim);
    }

    [HttpPost("{id:guid}/decision")]
    [ProducesResponseType<ClaimResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClaimResponse>> Decide(
        Guid id,
        ClaimDecisionRequest request,
        CancellationToken cancellationToken)
    {
        var claim = await claimService.DecideAsync(id, request, cancellationToken);
        return Ok(claim);
    }
}
