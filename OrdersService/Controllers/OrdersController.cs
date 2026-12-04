using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OrdersService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = new[]
            {
                new { OrderId = 1, ProductName = "Laptop", Quantity = 2 },
                new { OrderId = 2, ProductName = "Mouse", Quantity = 1 },
                new { OrderId = 3, ProductName = "Keyboard", Quantity = 5 }
            };
            return Ok(orders);
        }
    }
}
