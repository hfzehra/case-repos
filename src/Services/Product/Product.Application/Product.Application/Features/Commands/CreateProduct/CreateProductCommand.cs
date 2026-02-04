using Common.Models;
using MediatR;
using Product.Application.DTOs;

namespace Product.Application.Features.Commands.CreateProduct;

/// <summary>
/// CQRS Command for creating a new product.
/// Following Command Query Responsibility Segregation pattern.
/// </summary>
public record CreateProductCommand(
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    string? SKU,
    string? Category,
    string? ImageUrl,
    string CreatedBy
) : IRequest<ApiResponse<ProductDto>>;
