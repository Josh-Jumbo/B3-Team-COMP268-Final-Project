using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private IOrderService _orderService;
        private ILogger<OrdersController> _logger;

        public OrdersController(IOrderService service, ILogger<OrdersController> logger)
        {
            _orderService = service;
            _logger = logger;
        }

        // GET: api/Orders?customerId=1060
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetAll(
            [FromQuery] int? customerId)
        {
            // When a customer ID is supplied, retrieve their orders.
            if (customerId.HasValue)
            {
                var customerOrders =
                    await _orderService.GetByCustomerAsync(customerId);

                return Ok(customerOrders);
            }

            // Otherwise, retrieve all orders.
            var orders = await _orderService.GetAllAsync();

            return Ok(orders);
        }

        // GET: api/Orders/678
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDTO>> GetById(int id)
        {
            var order = await _orderService.GetByIdAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }
    }
}
