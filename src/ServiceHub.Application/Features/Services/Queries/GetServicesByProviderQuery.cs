using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Services.Queries;

/// <summary>
/// Get services by provider query
/// </summary>
public record GetServicesByProviderQuery(Guid ProviderId) : IRequest<IReadOnlyList<ServiceDto>>;