using LegacyOrders.Application;
using LegacyOrders.Domain;

namespace LegacyOrders.Infrastructure;

public sealed class FileOrderRepository
{
    private readonly string _path;
    public FileOrderRepository(string path)
    {
        _path = path;
    }

    public void Save(Order order)
    {
        if (!OrderService.IsEmailValid(order.CustomerEmail))
            throw new InvalidOperationException("Invalid email");

        var line = $"{order.Id};{order.CustomerEmail};{order.Total};{order.Country};{order.IsPriority}";
        File.AppendAllText(_path, line + Environment.NewLine);
    }
}
