using FreelancePlatform.Application.DTOs.Proposals;
using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.Domain.Repositories.Abstractions;
using FreelancePlatform.WebApi.Extensions;
using FreelancePlatform.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelancePlatform.WebApi.Controllers;

[ApiController]
[Route("api/orders/{orderId:int}/proposals")]
[Authorize]
public sealed class ProposalsController(
    IOrderService orderService,
    IIdGenerator idGenerator) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Freelancer))]
    [ProducesResponseType(typeof(ProposalDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        int orderId,
        [FromBody] CreateProposalRequest request,
        CancellationToken cancellationToken)
    {
        var proposal = await orderService.AddProposalAsync(new CreateProposalDto
        {
            Id = await idGenerator.NextIdAsync(cancellationToken),
            OrderId = orderId,
            FreelancerId = User.GetUserId(),
            Message = request.Message,
            ProposedPrice = request.ProposedPrice
        }, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, proposal);
    }

    [HttpPost("{proposalId:int}/accept")]
    [Authorize(Roles = nameof(UserRole.Client))]
    [ProducesResponseType(typeof(FreelancePlatform.Application.DTOs.Contracts.ContractDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Accept(
        int orderId,
        int proposalId,
        CancellationToken cancellationToken)
    {
        var contract = await orderService.AcceptProposalAsync(
            orderId,
            proposalId,
            User.GetUserId(),
            await idGenerator.NextIdAsync(cancellationToken),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, contract);
    }

    [HttpPost("{proposalId:int}/reject")]
    [Authorize(Roles = nameof(UserRole.Client))]
    [ProducesResponseType(typeof(ProposalDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Reject(
        int orderId,
        int proposalId,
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
