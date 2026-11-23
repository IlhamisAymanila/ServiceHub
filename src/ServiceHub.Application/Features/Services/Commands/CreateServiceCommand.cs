using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Services.Commands;

/// <summary>
/// Create service command
/// </summary>
public record CreateServiceCommand(
    string Name,
    string Description,
    string Category,
    decimal Price,
    int DurationMinutes,
    string? ImageUrl
) : IRequest<ServiceDto>;