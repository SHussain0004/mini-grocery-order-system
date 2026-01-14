[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    public OrdersController(IOrderService service) { _service = service; }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder(int productId, int quantity)
        => Ok(await _service.PlaceOrderAsync(productId, quantity));
}