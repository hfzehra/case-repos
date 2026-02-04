using EventBus.Events;

namespace EventBus.Events.Product;

/// <summary>
/// Event fired when a new product is created.
/// Used for notifying other microservices about new products.
/// </summary>
public class ProductCreatedEvent : IntegrationEvent
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public int StockQuantity { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}

/// <summary>
/// Event fired when a product is updated.
/// </summary>
public class ProductUpdatedEvent : IntegrationEvent
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public int StockQuantity { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
}

/// <summary>
/// Event fired when a product is deleted.
/// </summary>
public class ProductDeletedEvent : IntegrationEvent
{
    public Guid ProductId { get; set; }
    public string DeletedBy { get; set; } = string.Empty;
}
