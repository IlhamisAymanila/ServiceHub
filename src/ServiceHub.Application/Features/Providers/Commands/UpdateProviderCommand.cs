using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Providers.Commands;

/// <summary>
/// Update provider command
/// </summary>
public record UpdateProviderCommand(
    Guid Id,
    string BusinessName,
    string? Description,
    string? Address,
    string? City,
    string? PostalCode,
    string? BusinessPhone,
    string? WebsiteUrl
) : IRequest<ProviderDto>;