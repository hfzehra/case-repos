using Common.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Product.Application.DTOs;
using Product.Application.Features.Commands.CreateProduct;
using Product.Application.Features.Commands.DeleteProduct;
using Product.Application.Features.Commands.UpdateProduct;
using Product.Application.Features.Queries.GetAllProducts;
using Product.Application.Features.Queries.GetProductById;
using System.Security.Claims;

namespace Product.API.Controllers;

/// <summary>
/// Product controller handling CRUD operations.
/// Implements CQRS pattern through MediatR.
/// Uses JWT authentication for write operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IMediator mediator, ILogger<ProductsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Gets all products with optional filtering and pagination.
    /// Uses Redis Cache for optimization.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? category,
        [FromQuery] string? searchTerm,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting products - Page: {Page}, PageSize: {PageSize}", page, pageSize);
        
        var query = new GetAllProductsQuery(category, searchTerm, isActive, page, pageSize);
        var result = await _mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Gets a product by ID.
    /// Uses Redis Cache for optimization.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting product by ID: {ProductId}", id);
        
        var query = new GetProductByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);
        
        if (!result.Success)
        {
            return NotFound(result);
        }
        
        return Ok(result);
    }

    /// <summary>
    /// Creates a new product.
    /// Requires JWT authentication.
    /// Publishes ProductCreatedEvent for other microservices.
    /// </summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto, CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
        
        _logger.LogInformation("Creating product: {ProductName} by user: {UserId}", dto.Name, userId);
        
        var command = new CreateProductCommand(
            dto.Name,
            dto.Description,
            dto.Price,
            dto.StockQuantity,
            dto.SKU,
            dto.Category,
            dto.ImageUrl,
            userId
        );
        
        var result = await _mediator.Send(command, cancellationToken);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }
        
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result);
    }

    /// <summary>
    /// Updates an existing product.
    /// Requires JWT authentication.
    /// Invalidates cache after update.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDto dto, CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
        
        _logger.LogInformation("Updating product: {ProductId} by user: {UserId}", id, userId);
        
        var command = new UpdateProductCommand(
            id,
            dto.Name,
            dto.Description,
            dto.Price,
            dto.StockQuantity,
            dto.SKU,
            dto.Category,
            dto.ImageUrl,
            dto.IsActive,
            userId
        );
        
        var result = await _mediator.Send(command, cancellationToken);
        
        if (!result.Success)
        {
            if (result.Message == "Product not found")
            {
                return NotFound(result);
            }
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    /// <summary>
    /// Deletes a product (soft delete).
    /// Requires Admin role.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
        
        _logger.LogInformation("Deleting product: {ProductId} by user: {UserId}", id, userId);
        
        var command = new DeleteProductCommand(id, userId);
        var result = await _mediator.Send(command, cancellationToken);
        
        if (!result.Success)
        {
            if (result.Message == "Product not found")
            {
                return NotFound(result);
            }
            return BadRequest(result);
        }
        
        return Ok(result);
    }
}
