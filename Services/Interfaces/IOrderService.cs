using WWI.WebAPI.Data.DTOs;

namespace WWI.WebAPI.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDTO>> GetAllAsync();

        Task<OrderDTO?> GetByIdAsync(int id);

        Task<IEnumerable<OrderDTO>> GetByCustomerAsync(int? customerId);

        // User Story 3: one page of a customer's orders (newest first)
        Task<PagedResultDTO<OrderDTO>> GetPagedByCustomerAsync(
            int customerId, int page, int pageSize);

        // User Story 1,  create a new order from a previous order.
        Task<OrderDTO> ReorderAsync(ReorderRequestDTO request);
    }
}