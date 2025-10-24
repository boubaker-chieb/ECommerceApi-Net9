using ECommerceApi.Domain.Exceptions;

public class InsufficientStockException : DomainException
{
    public Guid ProductId { get; }
    public int RequestedQuantity { get; }
    public int AvailableQuantity { get; }
    public InsufficientStockException(Guid productId, int requestedQuantity, int availableQuantity)
    : base($"Insuffisant stock fot product {productId}, Requested Quantity: {requestedQuantity}, Available Quantity: {availableQuantity}")
    {
        ProductId = productId;
        RequestedQuantity = RequestedQuantity;
        AvailableQuantity = AvailableQuantity;
    }
}