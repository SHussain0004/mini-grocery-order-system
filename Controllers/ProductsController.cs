[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repo;
    public ProductsController(IProductRepository repo) { _repo = repo; }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
        => Ok(await _repo.GetAllAsync());
}