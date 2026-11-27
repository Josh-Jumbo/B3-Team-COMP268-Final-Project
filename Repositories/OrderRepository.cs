using Microsoft.EntityFrameworkCore;
using WWI.WebAPI.Data;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;

namespace WWI.WebAPI.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly WideWorldContext _context;
        private readonly ILogger<OrderRepository> _logger;

        public OrderRepository(WideWorldContext context, ILogger<OrderRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Retrieve all orders and their order lines.
        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(order => order.OrderLines)
                .OrderByDescending(order => order.OrderDate)
                .ThenByDescending(order => order.OrderId)
                .ToListAsync();
        }

        // Retrieve one order, or null if it does not exist.
        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(order => order.OrderLines)
                .FirstOrDefaultAsync(order => order.OrderId == id);
        }

        // Retrieve orders belonging to the selected customer.
        public async Task<IEnumerable<Order>> GetByCustomerAsync(
            int? customerId)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(order => order.CustomerId == customerId)
                .Include(order => order.OrderLines)
                .OrderByDescending(order => order.OrderDate)
                .ThenByDescending(order => order.OrderId)
                .ToListAsync();
        }
    }
}

