using FreelancePlatform.Application.DTOs.Reviews;
using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Domain.Repositories.Abstractions;
using FreelancePlatform.WebApi.Extensions;
using FreelancePlatform.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelancePlatform.WebApi.Controllers;

[ApiController]
[Route("api/contracts/{contractId:int}/reviews")]
[Authorize]
public sealed class ReviewsController(
    IReviewService reviewService,
    IIdGenerator idGenerator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        int contractId,
        [FromBody] CreateReviewRequest request,
        CancellationToken cancellationToken)
    {
        var review = await reviewService.AddAsync(new CreateReviewDto
        {
            Id = await idGenerator.NextIdAsync(cancellationToken),
            ContractId = contractId,
            ReviewerId = User.GetUserId(),
            TargetUserId = request.TargetUserId,
            Rating = request.Rating,
            Comment = request.Comment
        }, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, review);
    }
}
