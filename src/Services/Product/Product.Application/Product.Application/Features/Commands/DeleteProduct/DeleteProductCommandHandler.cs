using Common.Interfaces;
using Common.Models;
using EventBus.Abstractions;
using EventBus.Events.Product;
using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.Interfaces;
using Product.Domain.Interfaces;

namespace Product.Application.Features.Commands.DeleteProduct;

/// <summary>
/// Handler for DeleteProductCommand.
/// Implements soft delete pattern.
/// </summary>
public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, ApiResponse<bool>>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventBus _eventBus;
    private readonly ICacheService _cacheService;
    private readonly ILogger<DeleteProductCommandHandler> _logger;

    public DeleteProductCommandHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IEventBus eventBus,
        ICacheService cacheService,
        ILogger<DeleteProductCommandHandler> logger)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _eventBus = eventBus;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<ApiResponse<bool>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Deleting product: {ProductId}", request.Id);

            var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
            if (product == null)
            {
                return ApiResponse<bool>.FailureResponse("Product not found");
            }

            // Soft delete
            product.IsDeleted = true;
            product.IsActive = false;
            product.UpdatedBy = request.DeletedBy;
            product.UpdatedAt = DateTime.UtcNow;

            await _productRepository.UpdateAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Product deleted successfully: {ProductId}", product.Id);

            // Cache Invalidation
            await _cacheService.RemoveAsync($"product:{product.Id}", cancellationToken);
            await _cacheService.RemoveByPrefixAsync("products:", cancellationToken);

            // Publish event
            var productDeletedEvent = new ProductDeletedEvent
            {
                ProductId = product.Id,
                DeletedBy = request.DeletedBy
            };

            await _eventBus.PublishAsync(productDeletedEvent);

            return ApiResponse<bool>.SuccessResponse(true, "Product deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product: {ProductId}", request.Id);
            return ApiResponse<bool>.FailureResponse("An error occurred while deleting the product");
        }
    }
}
