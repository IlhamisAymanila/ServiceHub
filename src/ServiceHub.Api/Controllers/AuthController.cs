using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Auth.Commands;

namespace ServiceHub.Api.Controllers;

/// <summary>
/// Authentication controller
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAuthService _authService;
    private readonly ICurrentUserService _currentUserService;

    public AuthController(
        IMediator mediator,
        IAuthService authService,
        ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _authService = authService;
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Register a new user (Customer or Provider)
    /// </summary>
    [HttpPost("register")]
    [EnableRateLimiting("AuthRateLimit")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Register), result);
    }

    /// <summary>
    /// Get the currently authenticated user
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [EnableRateLimiting("AuthRateLimit")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
            return Unauthorized();

        var result = await _authService.GetCurrentUserAsync(userId.Value, cancellationToken);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Login with email and password
    /// </summary>
    [HttpPost("login")]
    [EnableRateLimiting("AuthRateLimit")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { message = "Invalid email or password" });
        }
    }

    /// <summary>
    /// Change the current user's password. Rotates SecurityStamp, invalidating all existing JWTs.
    /// </summary>
    [HttpPost("change-password")]
    [Authorize]
    [EnableRateLimiting("AuthRateLimit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ChangePasswordCommand(request.CurrentPassword, request.NewPassword);
        await _mediator.Send(command, cancellationToken);
        return Ok(new { message = "Password changed successfully. All existing sessions have been invalidated." });
    }

    /// <summary>
    /// Logout the current user. Rotates SecurityStamp, invalidating all existing JWTs (global revocation).
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [EnableRateLimiting("AuthRateLimit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var command = new LogoutCommand();
        await _mediator.Send(command, cancellationToken);
        return Ok(new { message = "Logged out successfully. All existing sessions have been invalidated." });
    }

    /// <summary>
    /// Deactivate the current user's account. Requires password confirmation.
    /// Soft-deletes the account and rotates SecurityStamp, invalidating all existing JWTs.
    /// </summary>
    [HttpPost("deactivate")]
    [Authorize]
    [EnableRateLimiting("AuthRateLimit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> DeactivateAccount(
        [FromBody] DeactivateAccountRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateAccountCommand(request.Password);
        await _mediator.Send(command, cancellationToken);
        return Ok(new { message = "Account deactivated successfully. All existing sessions have been invalidated." });
    }

    /// <summary>
    /// Request a password reset. Sends a reset link to the user's email if the account exists.
    /// Returns a generic success message regardless of whether the email exists (prevents account enumeration).
    /// </summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [EnableRateLimiting("AuthRateLimit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgotPasswordCommand command,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return Ok(new { message = "If an account exists for this email, a password reset link has been sent." });
    }

    /// <summary>
    /// Reset password using a valid reset token.
    /// Rotates SecurityStamp, invalidating all existing JWTs.
    /// </summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [EnableRateLimiting("AuthRateLimit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordCommand command,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return Ok(new { message = "Password reset successfully. All existing sessions have been invalidated." });
    }
}