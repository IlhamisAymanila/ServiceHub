using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Services.Commands;

/// <summary>
/// Update service command
/// </summary>
public record UpdateServiceCommand(
    Guid Id,
    string Name,
    string Description,
    string Category,
    decimal Price,
    int DurationMinutes,
    bool IsActive,
    string? ImageUrl
) : IRequest<ServiceDto>;