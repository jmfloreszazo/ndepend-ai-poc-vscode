using LegacyOrders.Application;
using LegacyOrders.Domain;

namespace LegacyOrders.Infrastructure;

public sealed class FileOrderRepository
{
    private readonly string _path;
    private readonly OrderService _service = new();

    public FileOrderRepository(string path)
    {
        _path = path;
    }

    public void Save(Order order)
    {
        if (!_service.IsEmailValid(order.CustomerEmail))
            throw new InvalidOperationException("Invalid email");

        var line = $"{order.Id};{order.CustomerEmail};{order.Total};{order.Country};{order.IsPriority}";
        File.AppendAllText(_path, line + Environment.NewLine);
    }
}
