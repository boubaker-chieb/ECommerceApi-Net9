

using ECommerceApi.Domain.ValueObjects;

namespace ECommerceApi.Domain.Entities;

public class Order : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; }
    public OrderStatus Status { get; private set; }
    public Money TotalAmount { get; private set; }
    public Address ShippingAddress { get; private set; }
    public DateTime ShippedAt { get; private set; }
    public DateTime DeliveredAt { get; private set; }
    private List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    private Order() { } // EF Core
    public Order(Guid customerId, Address shippingAdress)
    {
        CustomerId = customerId;
        ShippingAddress = shippingAdress;
        Status = OrderStatus.Pending;
        TotalAmount = Money.Zero();
    }
    public void AddItem(Product product, int quantity)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot modify items of a confirmed order");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(quantity));

        if (!product.HasSufficientStock(quantity))
            throw new InvalidOperationException("Insufficient stock for the requested quantity");

        var existingItem = _items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existingItem != null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + quantity);
        }
        else
        {
            var orderItem = new OrderItem(product.Id, product.Name, product.Price, quantity);
            _items.Add(orderItem);
        }

        RecalculateTotal();
        UpdateTimestamp();
    }

    public void RemoveItem(Guid productId)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot modify items of a confirmed order");

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            _items.Remove(item);
            RecalculateTotal();
            UpdateTimestamp();
        }
    }

    public void UpdateItemQuantity(Guid productId, int newQuantity)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot modify items of a confirmed order");

        if (newQuantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(newQuantity));

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            throw new InvalidOperationException("Item not found in order");

        item.UpdateQuantity(newQuantity);
        RecalculateTotal();
        UpdateTimestamp();
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Order is not in pending status");

        if (!_items.Any())
            throw new InvalidOperationException("Cannot confirm empty order");

        Status = OrderStatus.Confirmed;
        UpdateTimestamp();
    }

    public void Ship()
    {
        if (Status != OrderStatus.Confirmed)
            throw new InvalidOperationException("Order must be confirmed before shipping");

        Status = OrderStatus.Shipped;
        ShippedAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public void Deliver()
    {
        if (Status != OrderStatus.Shipped)
            throw new InvalidOperationException("Order must be shipped before delivery");

        Status = OrderStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Delivered)
            throw new InvalidOperationException("Cannot cancel delivered order");

        Status = OrderStatus.Cancelled;
        UpdateTimestamp();
    }

    private void RecalculateTotal()
    {
        var total = _items.Sum(item => item.LineTotal.Amount);
        TotalAmount = new Money(total, _items.FirstOrDefault()?.UnitPrice.Currency ?? "USD");
    }

    public int GetTotalItemCount() => _items.Sum(i => i.Quantity);
}