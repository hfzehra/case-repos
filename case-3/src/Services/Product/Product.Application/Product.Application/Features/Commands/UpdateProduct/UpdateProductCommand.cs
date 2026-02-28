using Common.Models;
using MediatR;
using Product.Application.DTOs;

namespace Product.Application.Features.Commands.UpdateProduct;

/// <summary>
/// CQRS Command for updating an existing product.
/// Requires JWT authentication for authorization.
/// </summary>
public record UpdateProductCommand(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    string? SKU,
    string? Category,
    string? ImageUrl,
    bool IsActive,
    string UpdatedBy
) : IRequest<ApiResponse<ProductDto>>;
