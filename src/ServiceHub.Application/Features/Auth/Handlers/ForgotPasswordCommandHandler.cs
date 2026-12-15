using System.Security.Cryptography;
using System.Text;
using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Auth.Commands;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Interfaces;

namespace ServiceHub.Application.Features.Auth.Handlers;

/// <summary>
/// Handler for ForgotPasswordCommand.
/// Looks up the user by email, generates a cryptographically secure reset token,
/// stores its SHA-256 hash, invalidates previous tokens, and sends the reset link via email.
/// Returns a generic success message regardless of whether the email exists (prevents account enumeration).
/// </summary>
public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _tokenRepository;
    private readonly IEmailService _emailService;
    private readonly EmailSettings _emailSettings;
    private readonly IServiceHubDbContext _dbContext;

    public ForgotPasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordResetTokenRepository tokenRepository,
        IEmailService emailService,
        EmailSettings emailSettings,
        IServiceHubDbContext dbContext)
    {
        _userRepository = userRepository;
        _tokenRepository = tokenRepository;
        _emailService = emailService;
        _emailSettings = emailSettings;
        _dbContext = dbContext;
    }

    public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        // Look up user by email - generic response if not found (no account enumeration)
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user != null && user.IsActive && !user.IsDeleted)
        {
            // Generate cryptographically secure random token (32 bytes = 256 bits of entropy)
            var tokenBytes = RandomNumberGenerator.GetBytes(32);
            var plainToken = Convert.ToBase64String(tokenBytes)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');

            // Compute SHA-256 hash - never store plaintext token
            var tokenHash = ComputeSha256Hash(plainToken);

            // Invalidate all previous unused, unexpired tokens for this user
            await _tokenRepository.InvalidateUserTokensAsync(user.Id, cancellationToken);

            // Create new token record (expires in 15 minutes)
            var resetToken = new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = tokenHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _tokenRepository.AddAsync(resetToken, cancellationToken);

            // Build reset link - frontend route with token as query parameter
            var resetLink = $"{_emailSettings.FromEmail}/reset-password?token={plainToken}";

            // Send email (failure is handled gracefully - no internal details exposed)
            try
            {
                await _emailService.SendAsync(
                    user.Email,
                    "Reset your password - ServiceHub",
                    BuildResetEmailHtml(user.FullName, resetLink, plainToken),
                    cancellationToken);
            }
            catch
            {
                // Log internally but don't expose details to the caller
                // The token is already stored; user can request another if email fails
            }
        }

        // Always return success to prevent account enumeration
        // Even if email doesn't exist or email sending failed, we don't reveal that
    }

    private static string ComputeSha256Hash(string input)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }

    private static string BuildResetEmailHtml(string fullName, string resetLink, string plainToken)
    {
        // Never log the plainToken - it's only used here to build the email body
        return $@"
<!DOCTYPE html>
<html>
<body style=""font-family: Arial, sans-serif; line-height: 1.6; color: #333;"">
    <div style=""max-width: 600px; margin: 0 auto; padding: 20px;"">
        <h2 style=""color: #2563eb;"">Reset Your Password</h2>
        <p>Hello {fullName},</p>
        <p>You requested a password reset for your ServiceHub account.</p>
        <p>Click the button below to reset your password. This link will expire in 15 minutes.</p>
        <div style=""text-align: center; margin: 30px 0;"">
            <a href=""{resetLink}"" style=""background-color: #2563eb; color: white; padding: 12px 24px; text-decoration: none; border-radius: 6px; font-weight: bold;"">Reset Password</a>
        </div>
        <p>If you didn't request this reset, you can safely ignore this email.</p>
        <p style=""font-size: 12px; color: #666;"">If the button doesn't work, copy and paste this link into your browser:</p>
        <p style=""font-size: 12px; word-break: break-all; color: #666;"">{resetLink}</p>
    </div>
</body>
</html>";
    }
}