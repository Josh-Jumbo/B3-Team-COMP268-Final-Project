using WWI.WebAPI.Data.DTOs;

namespace WWI.WebAPI.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDTO>> GetAllAsync();

        Task<OrderDTO?> GetByIdAsync(int id);

        Task<IEnumerable<OrderDTO>> GetByCustomerAsync(int? customerId);
    }
}
