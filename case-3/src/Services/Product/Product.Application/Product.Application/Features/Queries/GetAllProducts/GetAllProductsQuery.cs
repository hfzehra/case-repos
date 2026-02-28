using Common.Models;
using MediatR;
using Product.Application.DTOs;

namespace Product.Application.Features.Queries.GetAllProducts;

/// <summary>
/// CQRS Query for getting all products with optional filtering.
/// Uses Redis Cache for optimization.
/// </summary>
public record GetAllProductsQuery(
    string? Category = null,
    string? SearchTerm = null,
    bool? IsActive = null,
    int Page = 1,
    int PageSize = 10
) : IRequest<ApiResponse<PagedResult<ProductDto>>>;

/// <summary>
/// Paged result for list queries.
/// </summary>
public record PagedResult<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int Page,
    int PageSize
)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
