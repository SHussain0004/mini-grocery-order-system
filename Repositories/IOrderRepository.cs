public interface IOrderRepository
{
    Task CreateAsync(Order order);
}