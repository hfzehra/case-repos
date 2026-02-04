using AutoMapper;
using Common.Models;
using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.DTOs;
using Product.Application.Interfaces;
using Product.Domain.Interfaces;

namespace Product.Application.Features.Queries.GetAllProducts;

/// <summary>
/// Handler for GetAllProductsQuery.
/// Implements CQRS pattern - handles read operations.
/// Uses Redis Cache for query optimization.
/// </summary>
public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, ApiResponse<PagedResult<ProductDto>>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;
    private readonly ILogger<GetAllProductsQueryHandler> _logger;
    private const int CacheExpirationMinutes = 15;

    public GetAllProductsQueryHandler(
        IProductRepository productRepository,
        IMapper mapper,
        ICacheService cacheService,
        ILogger<GetAllProductsQueryHandler> logger)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<ApiResponse<PagedResult<ProductDto>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Generate cache key based on query parameters
            var cacheKey = $"products:page{request.Page}:size{request.PageSize}:cat{request.Category}:search{request.SearchTerm}:active{request.IsActive}";

            // Try to get from cache first
            var cachedResult = await _cacheService.GetAsync<PagedResult<ProductDto>>(cacheKey, cancellationToken);
            if (cachedResult != null)
            {
                _logger.LogInformation("Products retrieved from cache with key: {CacheKey}", cacheKey);
                return ApiResponse<PagedResult<ProductDto>>.SuccessResponse(cachedResult);
            }

            // Get products from database
            IEnumerable<Domain.Entities.ProductEntity> products;

            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                products = await _productRepository.SearchAsync(request.SearchTerm, cancellationToken);
            }
            else if (!string.IsNullOrEmpty(request.Category))
            {
                products = await _productRepository.GetByCategoryAsync(request.Category, cancellationToken);
            }
            else if (request.IsActive == true)
            {
                products = await _productRepository.GetActiveProductsAsync(cancellationToken);
            }
            else
            {
                products = await _productRepository.GetAllAsync(cancellationToken);
            }

            // Filter deleted products
            var filteredProducts = products.Where(p => !p.IsDeleted);

            // Apply IsActive filter if specified
            if (request.IsActive.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => p.IsActive == request.IsActive.Value);
            }

            var productList = filteredProducts.ToList();
            var totalCount = productList.Count;

            // Apply pagination
            var pagedProducts = productList
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var productDtos = _mapper.Map<IEnumerable<ProductDto>>(pagedProducts);

            var result = new PagedResult<ProductDto>(
                productDtos,
                totalCount,
                request.Page,
                request.PageSize
            );

            // Store in cache
            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(CacheExpirationMinutes), cancellationToken);
            _logger.LogInformation("Products stored in cache with key: {CacheKey}", cacheKey);

            return ApiResponse<PagedResult<ProductDto>>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting products");
            return ApiResponse<PagedResult<ProductDto>>.FailureResponse("An error occurred while getting products");
        }
    }
}
