using AutoMapper;
using Common.Interfaces;
using Common.Models;
using EventBus.Abstractions;
using EventBus.Events.Product;
using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.DTOs;
using Product.Domain.Entities;
using Product.Domain.Interfaces;

namespace Product.Application.Features.Commands.CreateProduct;

/// <summary>
/// Handler for CreateProductCommand.
/// Implements CQRS pattern - handles write operations.
/// Publishes event after successful creation for Event-Driven Architecture.
/// </summary>
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ApiResponse<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IEventBus _eventBus;
    private readonly ILogger<CreateProductCommandHandler> _logger;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IEventBus eventBus,
        ILogger<CreateProductCommandHandler> logger)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<ApiResponse<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Creating product: {ProductName}", request.Name);

            // Check for duplicate SKU
            if (!string.IsNullOrEmpty(request.SKU))
            {
                var existingProduct = await _productRepository.GetBySkuAsync(request.SKU, cancellationToken);
                if (existingProduct != null)
                {
                    return ApiResponse<ProductDto>.FailureResponse("A product with this SKU already exists");
                }
            }

            // Create product entity
            var product = new ProductEntity
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                SKU = request.SKU,
                Category = request.Category,
                ImageUrl = request.ImageUrl,
                CreatedBy = request.CreatedBy,
                IsActive = true
            };

            // Save to database asynchronously
            await _productRepository.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Product created successfully with ID: {ProductId}", product.Id);

            // Publish event for other microservices (Event-Driven Architecture)
            var productCreatedEvent = new ProductCreatedEvent
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                StockQuantity = product.StockQuantity,
                CreatedBy = request.CreatedBy
            };

            await _eventBus.PublishAsync(productCreatedEvent);
            _logger.LogInformation("ProductCreatedEvent published for product: {ProductId}", product.Id);

            var productDto = _mapper.Map<ProductDto>(product);
            return ApiResponse<ProductDto>.SuccessResponse(productDto, "Product created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product: {ProductName}", request.Name);
            return ApiResponse<ProductDto>.FailureResponse("An error occurred while creating the product");
        }
    }
}
