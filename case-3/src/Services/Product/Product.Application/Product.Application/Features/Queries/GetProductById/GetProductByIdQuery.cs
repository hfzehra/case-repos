using Common.Models;
using MediatR;
using Product.Application.DTOs;

namespace Product.Application.Features.Queries.GetProductById;

/// <summary>
/// CQRS Query for getting a product by ID.
/// Uses Redis Cache for optimization.
/// </summary>
public record GetProductByIdQuery(Guid Id) : IRequest<ApiResponse<ProductDto>>;
