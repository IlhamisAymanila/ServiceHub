using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Auth.Commands;

/// <summary>
/// Register command
/// </summary>
public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string Role,
    string? BusinessName = null,
    string? Description = null,
    string? Address = null,
    string? City = null,
    string? PostalCode = null,
    string? BusinessPhone = null,
    string? WebsiteUrl = null
) : IRequest<AuthResponse>;