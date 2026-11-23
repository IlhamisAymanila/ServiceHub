using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Services.Queries;

/// <summary>
/// Get services query with filtering and pagination
/// </summary>
public record GetServicesQuery(
    string? Category = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    string? SearchTerm = null,
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResult<ServiceDto>>;