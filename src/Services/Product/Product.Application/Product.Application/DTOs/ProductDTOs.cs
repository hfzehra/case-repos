namespace Product.Application.DTOs;

/// <summary>
/// DTO for product response.
/// </summary>
public record ProductDto(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    string? SKU,
    string? Category,
    bool IsActive,
    string? ImageUrl,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

/// <summary>
/// DTO for creating a product.
/// </summary>
public record CreateProductDto(
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    string? SKU,
    string? Category,
    string? ImageUrl
);

/// <summary>
/// DTO for updating a product.
/// </summary>
public record UpdateProductDto(
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    string? SKU,
    string? Category,
    string? ImageUrl,
    bool IsActive
);
