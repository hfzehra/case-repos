using Common.Interfaces;
using Product.Domain.Entities;

namespace Product.Domain.Interfaces;

/// <summary>
/// Product repository interface extending generic repository.
/// Follows Interface Segregation Principle (ISP).
/// </summary>
public interface IProductRepository : IRepository<ProductEntity>
{
    Task<IEnumerable<ProductEntity>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProductEntity>> GetActiveProductsAsync(CancellationToken cancellationToken = default);
    Task<ProductEntity?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProductEntity>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}
