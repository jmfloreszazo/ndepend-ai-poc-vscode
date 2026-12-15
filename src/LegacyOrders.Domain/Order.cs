namespace LegacyOrders.Domain;

public sealed class Order
{
    public Guid Id { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public bool IsPriority { get; set; }
    public string Country { get; set; } = string.Empty;
}
