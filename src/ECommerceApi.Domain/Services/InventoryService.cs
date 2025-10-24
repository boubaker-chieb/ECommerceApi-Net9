using ECommerceApi.Domain.Entities;
using ECommerceApi.Domain.Exceptions;

namespace ECommerceApi.Domain.Services;

public interface IInventoryService
{
    bool IsProductInStock(Product product, int requestedQuantity);
    void ReserveStock(Product product, int quantity);
    void ReleaseStock(Product product, int quantity);
}

public class InventoryService : IInventoryService
{
    public bool IsProductInStock(Product product, int requestedQuantity)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (requestedQuantity <= 0)
            throw new ArgumentException("Requested quantity must be positive", nameof(requestedQuantity));

        return product.IsActive && product.HasSufficientStock(requestedQuantity);
    }

    public void ReserveStock(Product product, int quantity)
    {
         if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(quantity));

        if (!product.IsActive)
            throw new InvalidOperationException("Cannot reserve stock for inactive product");

        if (!product.HasSufficientStock(quantity))
            throw new InsufficientStockException(product.Id, quantity, product.StockQuantity);

        product.ReduceStock(quantity);
    }

    public void ReleaseStock(Product product, int quantity)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(quantity));

        product.IncreaseStock(quantity);
    }
}