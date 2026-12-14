using FreelancePlatform.Application.DTOs.Users;
using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.Domain.Repositories.Abstractions;
using FreelancePlatform.WebApi.Models;
using FreelancePlatform.WebApi.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelancePlatform.WebApi.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public sealed class AuthController(
    IUserService userService,
    IIdGenerator idGenerator,
    IPasswordHashService passwordHashService,
    JwtTokenGenerator tokenGenerator) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Role is not UserRole.Client and not UserRole.Freelancer)
            return BadRequest("Допустимые роли: Client или Freelancer.");

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existingUser = await userService.GetCredentialsByEmailAsync(
            normalizedEmail, cancellationToken);

        if (existingUser is not null)
            return Conflict(new { message = "Пользователь с таким Email уже существует." });

        var id = await idGenerator.NextIdAsync(cancellationToken);
        var passwordHash = passwordHashService.Hash(request.Password);

        var user = await userService.CreateAsync(new CreateUserDto
        {
            Id = id,
            Name = request.Name,
            Email = normalizedEmail,
            PasswordHash = passwordHash,
            Role = request.Role
        }, cancellationToken);

        var token = tokenGenerator.Create(user.Id, user.Email, user.Role);

        return StatusCode(StatusCodes.Status201Created, new AuthResponse(
            token.Token,
            "Bearer",
            token.ExpiresAt,
            user));
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userService.GetCredentialsByEmailAsync(
            request.Email, cancellationToken);

        if (user is null ||
            !passwordHashService.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Неверный Email или пароль." });
        }

        var token = tokenGenerator.Create(user.Id, user.Email, user.Role);
        var publicUser = await userService.GetByIdAsync(user.Id, cancellationToken);

        return Ok(new AuthResponse(
            token.Token,
            "Bearer",
            token.ExpiresAt,
            publicUser!));
    }
}
