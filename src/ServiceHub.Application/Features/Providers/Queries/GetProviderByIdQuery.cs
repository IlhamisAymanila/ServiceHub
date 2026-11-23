using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Providers.Queries;

/// <summary>
/// Get provider by ID query
/// </summary>
public record GetProviderByIdQuery(Guid Id) : IRequest<ProviderDto?>;