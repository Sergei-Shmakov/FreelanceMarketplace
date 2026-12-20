using FreelancePlatform.Application.DTOs.Reviews;
using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.WebApi.Extensions;
using FreelancePlatform.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelancePlatform.WebApi.Controllers;

[ApiController]
[Route("api/contracts/{contractId:guid}/reviews")]
[Authorize]
public sealed class ReviewsController(
    IReviewService reviewService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        Guid contractId,
        [FromBody] CreateReviewRequest request,
        CancellationToken cancellationToken)
    {
        if (contractId == Guid.Empty)
            return BadRequest(new { message = "Укажите корректный ID контракта." });

        var reviewerId = User.GetUserId();
        if (request.TargetUserId == Guid.Empty)
            return BadRequest(new { message = "Укажите ID второго участника контракта в формате GUID." });

        var review = await reviewService.AddAsync(new CreateReviewDto
        {
            ContractId = contractId,
            ReviewerId = reviewerId,
            TargetUserId = request.TargetUserId,
            Rating = request.Rating,
            Comment = request.Comment
        }, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, review);
    }
}
