using Common.Models;
using MediatR;

namespace Product.Application.Features.Commands.DeleteProduct;

/// <summary>
/// CQRS Command for deleting a product (soft delete).
/// </summary>
public record DeleteProductCommand(
    Guid Id,
    string DeletedBy
) : IRequest<ApiResponse<bool>>;
