using AutoMapper;
using Common.Interfaces;
using Common.Models;
using EventBus.Abstractions;
using EventBus.Events.Product;
using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.DTOs;
using Product.Application.Interfaces;
using Product.Domain.Interfaces;

namespace Product.Application.Features.Commands.UpdateProduct;

/// <summary>
/// Handler for UpdateProductCommand.
/// Implements CQRS pattern - handles write operations.
/// Invalidates cache after update for consistency.
/// </summary>
public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ApiResponse<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IEventBus _eventBus;
    private readonly ICacheService _cacheService;
    private readonly ILogger<UpdateProductCommandHandler> _logger;

    public UpdateProductCommandHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IEventBus eventBus,
        ICacheService cacheService,
        ILogger<UpdateProductCommandHandler> logger)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _eventBus = eventBus;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<ApiResponse<ProductDto>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Updating product: {ProductId}", request.Id);

            var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
            if (product == null)
            {
                return ApiResponse<ProductDto>.FailureResponse("Product not found");
            }

            // Update product properties
            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;
            product.SKU = request.SKU;
            product.Category = request.Category;
            product.ImageUrl = request.ImageUrl;
            product.IsActive = request.IsActive;
            product.UpdatedBy = request.UpdatedBy;
            product.UpdatedAt = DateTime.UtcNow;

            await _productRepository.UpdateAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Product updated successfully: {ProductId}", product.Id);

            // Cache Invalidation - Remove cached product data
            await _cacheService.RemoveAsync($"product:{product.Id}", cancellationToken);
            await _cacheService.RemoveByPrefixAsync("products:", cancellationToken);
            _logger.LogInformation("Cache invalidated for product: {ProductId}", product.Id);

            // Publish event for other microservices
            var productUpdatedEvent = new ProductUpdatedEvent
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                StockQuantity = product.StockQuantity,
                UpdatedBy = request.UpdatedBy
            };

            await _eventBus.PublishAsync(productUpdatedEvent);
            _logger.LogInformation("ProductUpdatedEvent published for product: {ProductId}", product.Id);

            var productDto = _mapper.Map<ProductDto>(product);
            return ApiResponse<ProductDto>.SuccessResponse(productDto, "Product updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product: {ProductId}", request.Id);
            return ApiResponse<ProductDto>.FailureResponse("An error occurred while updating the product");
        }
    }
}
