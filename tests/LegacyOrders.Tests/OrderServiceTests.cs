using Xunit;
using LegacyOrders.Application;
using LegacyOrders.Domain;

namespace LegacyOrders.Tests;

public class OrderServiceTests
{
    [Fact]
    public void CalculateDiscount_caps_total_discount()
    {
        var service = new OrderService();
        var order = new Order { Total = 800, IsPriority = true, Country = "ES", CustomerEmail = "demo@example.com" };

        var result = service.CalculateDiscount(order, true, true, 11, true);

        Assert.Equal(25m, result);
    }
    [Theory]
    [InlineData("ES", true, 50, 2)]
    [InlineData("ES", false, 50, 1)]
    [InlineData("PT", false, 150, 6)]
    [InlineData("PT", false, 350, 7)]
    [InlineData("FR", false, 50, 0)]
    public void CalculateDiscount_preserves_country_rules(string country, bool priority, int total, int expected)
    {
        var service = new OrderService();
        var order = new Order { Total = total, IsPriority = priority, Country = country };
        Assert.Equal((decimal)expected, service.CalculateDiscount(order, false, false, 0, false));
    }
}
