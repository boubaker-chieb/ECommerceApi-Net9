using ECommerceApi.Domain.Entities;
using ECommerceApi.Domain.ValueObjects;

namespace ECommerceApi.Domain.Services;

public interface IPricingService
{
    Money CalculateOrderTotal(Order order);
    Money ApplyDiscount(Money originalPrice, decimal discountPercentage);
}

public class PricingService : IPricingService
{
    public Money CalculateOrderTotal(Order order)
    {
        if (!order.Items.Any())
            return Money.Zero();

        var currency = order.Items.First().UnitPrice.Currency;
        var total = order.Items.Sum(item => item.LineTotal.Amount);
        
        return new Money(total, currency);
    }

    public Money ApplyDiscount(Money originalPrice, decimal discountPercentage)
    {
        if (discountPercentage < 0 || discountPercentage > 100)
            throw new ArgumentException("Discount percentage must be between 0 and 100", nameof(discountPercentage));

        var discountAmount = originalPrice.Amount * (discountPercentage / 100);
        return new Money(originalPrice.Amount - discountAmount, originalPrice.Currency);
    }
}