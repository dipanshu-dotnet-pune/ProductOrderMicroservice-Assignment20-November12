using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Order> _orders = new();
        private readonly ProductApiClient _productClient;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(ProductApiClient productClient, ILogger<OrdersController> logger)
        {
            _productClient = productClient;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAll() => Ok(_orders);

        [HttpPost]
        public async Task<ActionResult<Order>> Create([FromBody] Order order)
        {
            // Validate input
            if (order.Quantity <= 0) return BadRequest("Quantity must be > 0");

            // Call ProductService via typed HttpClient
            var product = await _productClient.GetProductByIdAsync(order.ProductId);
            if (product == null)
            {
                _logger.LogWarning("Product {ProductId} not found in ProductService", order.ProductId);
                return BadRequest($"Product with id {order.ProductId} not found.");
            }

            // Calculate total price
            order.TotalPrice = order.Quantity * product.Price;

            // Assign Id and store
            order.Id = _orders.Any() ? _orders.Max(o => o.Id) + 1 : 1;
            _orders.Add(order);

            return CreatedAtAction(nameof(GetAll), new { id = order.Id }, order);
        }
    }
}
