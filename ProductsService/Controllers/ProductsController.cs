using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new[]
            {
                new { ProductId = 1, ProductName = "Laptop", Price = 1200.00 },
                new { ProductId = 2, ProductName = "Mouse", Price = 25.00 },
                new { ProductId = 3, ProductName = "Keyboard", Price = 45.00 }
            };
            return Ok(products);
        }
    }
}
