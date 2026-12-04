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
        // Save a new order and its lines in one transaction (User Story 1).
        // SaveChangesAsync inserts the order first, so the database generates the OrderId,
       
        public async Task<Order> AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order;
        }

        // Retrieve ONE PAGE of the selected customer's orders (User Story 3).
        public async Task<(IEnumerable<Order> Items, int TotalCount)> GetPagedByCustomerAsync(
            int customerId, int page, int pageSize)
        {
            // Only this customer's orders.
            var query = _context.Orders
                .AsNoTracking()
                .Where(order => order.CustomerId == customerId);

            // Total number of orders for the customer (used for "Page x of y").
            var totalCount = await query.CountAsync();

            // Newest first; OrderId breaks ties so paging is stable.
            // Skip jumps over the earlier pages, Take returns one page.
            var items = await query
                .Include(order => order.OrderLines)
                .OrderByDescending(order => order.OrderDate)
                .ThenByDescending(order => order.OrderId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}