// Original 2013 project: ED2_GRASP_LowCoupling.
// Low coupling: OrderService depends on small contracts, not concrete infrastructure details.

namespace CSOOP26.GRASP.LowCoupling;

internal interface IOrderRepository { void Save(Order order); }
internal interface IOrderNotifier { void Notify(Order order); }
internal sealed record Order(Guid Id, decimal Total);

internal sealed class InMemoryOrderRepository : IOrderRepository
{
    public void Save(Order order) => Console.WriteLine($"Saved {order.Id}");
}

internal sealed class ConsoleOrderNotifier : IOrderNotifier
{
    public void Notify(Order order) => Console.WriteLine($"Order total: {order.Total:C}");
}

internal sealed class OrderService(IOrderRepository repository, IOrderNotifier notifier)
{
    public void Place(Order order)
    {
        repository.Save(order);
        notifier.Notify(order);
    }
}

internal static class Program
{
    private static void Main()
    {
        var service = new OrderService(new InMemoryOrderRepository(), new ConsoleOrderNotifier());
        service.Place(new Order(Guid.NewGuid(), 125m));
    }
}
