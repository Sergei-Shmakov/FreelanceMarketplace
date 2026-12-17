using FreelancePlatform.Application.DTOs.Proposals;
using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.WebApi.Extensions;
using FreelancePlatform.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelancePlatform.WebApi.Controllers;

[ApiController]
[Route("api/orders/{orderId:guid}/proposals")]
[Authorize]
public sealed class ProposalsController(
    IOrderService orderService,
    ) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Freelancer))]
    [ProducesResponseType(typeof(ProposalDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        Guid orderId,
        [FromBody] CreateProposalRequest request,
        CancellationToken cancellationToken)
    {
        var proposal = await orderService.AddProposalAsync(new CreateProposalDto
        {
            OrderId = orderId,
            FreelancerId = User.GetUserId(),
            Message = request.Message,
            ProposedPrice = request.ProposedPrice
        }, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, proposal);
    }

    [HttpPost("{proposalId:guid}/accept")]
    [Authorize(Roles = nameof(UserRole.Client))]
    [ProducesResponseType(typeof(FreelancePlatform.Application.DTOs.Contracts.ContractDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Accept(
        Guid orderId,
        Guid proposalId,
        CancellationToken cancellationToken)
    {
        var contract = await orderService.AcceptProposalAsync(
            orderId,
            proposalId,
            User.GetUserId(),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, contract);
    }

    [HttpPost("{proposalId:guid}/reject")]
    [Authorize(Roles = nameof(UserRole.Client))]
    [ProducesResponseType(typeof(ProposalDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Reject(
        Guid orderId,
        Guid proposalId,
        CancellationToken cancellationToken)
    {
        var proposal = await orderService.RejectProposalAsync(
            orderId,
            proposalId,
            User.GetUserId(),
            cancellationToken);

        return Ok(proposal);
    }
}
