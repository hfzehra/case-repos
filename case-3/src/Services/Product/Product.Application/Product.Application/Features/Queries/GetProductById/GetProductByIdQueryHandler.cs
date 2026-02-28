using AutoMapper;
using Common.Models;
using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.DTOs;
using Product.Application.Interfaces;
using Product.Domain.Interfaces;

namespace Product.Application.Features.Queries.GetProductById;

/// <summary>
/// Handler for GetProductByIdQuery.
/// Implements CQRS pattern - handles read operations.
/// Uses Redis Cache for query optimization.
/// </summary>
public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ApiResponse<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;
    private readonly ILogger<GetProductByIdQueryHandler> _logger;
    private const int CacheExpirationMinutes = 30;

    public GetProductByIdQueryHandler(
        IProductRepository productRepository,
        IMapper mapper,
        ICacheService cacheService,
        ILogger<GetProductByIdQueryHandler> logger)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<ApiResponse<ProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var cacheKey = $"product:{request.Id}";

            // Try to get from cache first
            var cachedProduct = await _cacheService.GetAsync<ProductDto>(cacheKey, cancellationToken);
            if (cachedProduct != null)
            {
                _logger.LogInformation("Product {ProductId} retrieved from cache", request.Id);
                return ApiResponse<ProductDto>.SuccessResponse(cachedProduct);
            }

            // If not in cache, get from database
            var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
            if (product == null || product.IsDeleted)
            {
                return ApiResponse<ProductDto>.FailureResponse("Product not found");
            }

            var productDto = _mapper.Map<ProductDto>(product);

            // Store in cache
            await _cacheService.SetAsync(cacheKey, productDto, TimeSpan.FromMinutes(CacheExpirationMinutes), cancellationToken);
            _logger.LogInformation("Product {ProductId} stored in cache", request.Id);

            return ApiResponse<ProductDto>.SuccessResponse(productDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting product: {ProductId}", request.Id);
            return ApiResponse<ProductDto>.FailureResponse("An error occurred while getting the product");
        }
    }
}
