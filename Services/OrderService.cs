public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    private readonly IProductRepository _productRepo;
    private readonly IOrderRepository _orderRepo;

    public OrderService(AppDbContext context, IProductRepository productRepo, IOrderRepository orderRepo)
    {
        _context = context;
        _productRepo = productRepo;
        _orderRepo = orderRepo;
    }

    public async Task<string> PlaceOrderAsync(int productId, int quantity)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var product = await _productRepo.GetByIdAsync(productId);
        if (product == null) return "Product not found";
        if (product.Stock < quantity) return "Insufficient stock";

        product.Stock -= quantity;
        await _productRepo.UpdateAsync(product);

        var order = new Order
        {
            ProductId = productId,
            Quantity = quantity,
            TotalPrice = product.Price * quantity,
            CreatedAt = DateTime.UtcNow
        };

        await _orderRepo.CreateAsync(order);
        await transaction.CommitAsync();
        return "Order placed successfully";
    }
}