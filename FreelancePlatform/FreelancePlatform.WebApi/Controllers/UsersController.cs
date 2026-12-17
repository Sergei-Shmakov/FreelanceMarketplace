using FreelancePlatform.Application.DTOs.Users;
using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.WebApi.Extensions;
using FreelancePlatform.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelancePlatform.WebApi.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController(
    IUserService userService,
    IReviewService reviewService,
    ) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<UserDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await userService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var user = await userService.GetByIdAsync(id, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpGet("{id:guid}/reviews")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyCollection<FreelancePlatform.Application.DTOs.Reviews.ReviewDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReviews(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await reviewService.GetForUserAsync(id, cancellationToken));
    }

    [HttpPost("me/skills")]
    [Authorize(Roles = nameof(UserRole.Freelancer))]
    [ProducesResponseType(typeof(SkillDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> AddSkill(
        [FromBody] AddSkillRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var skill = await userService.AddSkillAsync(new AddSkillDto
        {
            UserId = userId,
            Name = request.Name
        }, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = userId }, skill);
    }

    [HttpPost("me/portfolio")]
    [Authorize(Roles = nameof(UserRole.Freelancer))]
    [ProducesResponseType(typeof(PortfolioItemDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> AddPortfolioItem(
        [FromBody] AddPortfolioItemRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var item = await userService.AddPortfolioItemAsync(new AddPortfolioItemDto
        {
            UserId = userId,
            Title = request.Title,
            Description = request.Description,
            ImageUrl = request.ImageUrl
        }, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = userId }, item);
    }
}
