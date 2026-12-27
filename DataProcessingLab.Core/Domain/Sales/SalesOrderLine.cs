namespace DataProcessingLab.Core.Domain.Sales;

public sealed class SalesOrderLine
{
    public string? OrderLineId { get; }
    public string OrderId { get; }
    public DateOnly OrderDate { get; }
    public string? CustomerId { get; }
    public string ProductId { get; }
    public string? ProductName { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }

    public decimal LineTotal => Quantity * UnitPrice;

    public SalesOrderLine(
        string orderId,
        DateOnly orderDate,
        string productId,
        int quantity,
        decimal unitPrice,
        string? orderLineId = null,
        string? customerId = null,
        string? productName = null)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            throw new ArgumentException("Order ID is required.", nameof(orderId));

        if (string.IsNullOrWhiteSpace(productId))
            throw new ArgumentException("Product ID is required.", nameof(productId));

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        if (unitPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice));

        OrderId = orderId;
        OrderDate = orderDate;
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;

        OrderLineId = orderLineId;
        CustomerId = customerId;
        ProductName = productName;
    }
}