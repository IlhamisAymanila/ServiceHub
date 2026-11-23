using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Providers.Queries;

/// <summary>
/// Get providers query with filtering and pagination
/// </summary>
public record GetProvidersQuery(
    string? SearchTerm = null,
    string? City = null,
    bool? IsVerified = null,
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResult<ProviderDto>>;