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

        // GET: api/Orders/customer/938?page=2&pageSize=5
        // One page of a single customer's orders, newest first (User Story 3).
        [HttpGet("customer/{customerId:int}")]
        public async Task<ActionResult<PagedResultDTO<OrderDTO>>> GetPagedByCustomer(
            int customerId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 5)
        {
            // Keep the values in a sensible range.
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 5;
            if (pageSize > 50) pageSize = 50;

            var result =
                await _orderService.GetPagedByCustomerAsync(customerId, page, pageSize);

            return Ok(result);
        }

        // POST: api/Orders/reorder
        // User Story 1, save a new order copied from a previous order.
        [HttpPost("reorder")]
        public async Task<ActionResult<OrderDTO>> Reorder(ReorderRequestDTO request)
        {
            try
            {
                var created = await _orderService.ReorderAsync(request);

                // Location points at the new order.
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = created.OrderId },
                    created);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}