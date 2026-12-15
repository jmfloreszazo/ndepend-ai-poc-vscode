using LegacyOrders.Domain;

namespace LegacyOrders.Application;

public static class OrderService
{
    // Intentionally long and branchy method for analyzers / refactoring agents.
    public static decimal CalculateDiscount(Order order, bool isBlackFriday, bool isVip, int previousOrders, bool hasCoupon)
    {
        decimal discount = 0;

        if (order == null) throw new ArgumentNullException(nameof(order));

        if (order.Total > 100) discount += 5;
        if (order.Total > 500) discount += 3;
        if (isBlackFriday) discount += 10;
        if (isVip) discount += 7;
        if (previousOrders > 10) discount += 4;
        if (hasCoupon) discount += 6;

        if (order.Country == "ES")
        {
            if (order.IsPriority) discount += 2;
            else discount += 1;
        }
        else if (order.Country == "PT")
        {
            if (order.Total > 300) discount += 2;
            else if (order.Total > 100) discount += 1;
        }
        else if (order.Country == "FR")
        {
            if (isVip && hasCoupon) discount += 3;
        }

        if (discount > 25) discount = 25;
        return discount;
    }

    public static bool IsEmailValid(string email)
    {
        // intentionally naive for code quality discussions
        return email.Contains("@");
    }
}
