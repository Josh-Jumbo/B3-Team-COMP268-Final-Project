using WWI.WebAPI.Models;

namespace WWI.WebAPI.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllAsync();

        Task<Order?> GetByIdAsync(int id);

        Task<IEnumerable<Order>> GetByCustomerAsync(int? customerId);

        // User Story 3: one page of a customer's orders (newest first)
        // plus the customer's total number of orders.
        Task<(IEnumerable<Order> Items, int TotalCount)> GetPagedByCustomerAsync(
            int customerId, int page, int pageSize);

        // User Story 1 t0 save a new order together with its order lines.
        Task<Order> AddAsync(Order order);
    }


}
