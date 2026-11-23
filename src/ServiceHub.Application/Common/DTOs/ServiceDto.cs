namespace ServiceHub.Application.Common.DTOs;

/// <summary>
/// Service DTO
/// </summary>
public record ServiceDto(
    Guid Id,
    string Name,
    string Description,
    string Category,
    decimal Price,
    int DurationMinutes,
    bool IsActive,
    string? ImageUrl,
    Guid ProviderId,
    string ProviderName,
    DateTime CreatedAt
);

/// <summary>
/// Create service request DTO
/// </summary>
public record CreateServiceRequest(
    string Name,
    string Description,
    string Category,
    decimal Price,
    int DurationMinutes,
    string? ImageUrl
);

/// <summary>
/// Update service request DTO
/// </summary>
public record UpdateServiceRequest(
    Guid Id,
    string Name,
    string Description,
    string Category,
    decimal Price,
    int DurationMinutes,
    bool IsActive,
    string? ImageUrl
);

/// <summary>
/// Service filter/query parameters
/// </summary>
public record ServiceFilter(
    string? Category = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    string? SearchTerm = null,
    int Page = 1,
    int PageSize = 10
);

/// <summary>
/// Paged result DTO
/// </summary>
public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize
)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}