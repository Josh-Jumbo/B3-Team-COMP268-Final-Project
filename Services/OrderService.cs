using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IStockItemRepository _stockItemRepo;
        private readonly ILogger<OrderService> _logger;

        public OrderService(IOrderRepository repo, ILogger<OrderService> logger)
        {
            _orderRepo = repo;
            _logger = logger;

        }

        // Retrieve all orders and convert them into DTOs.
        public async Task<IEnumerable<OrderDTO>> GetAllAsync()
        {
            var orders = await _orderRepo.GetAllAsync();

            return orders.Select(order => MapToDTO(order)).ToList();
        }

        // Retrieve one order and convert it into a DTO.
        public async Task<OrderDTO?> GetByIdAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);

            if (order == null)
            {
                return null;
            }

            return MapToDTO(order);
        }

        // Retrieve orders for a customer and convert them into DTOs.
        public async Task<IEnumerable<OrderDTO>> GetByCustomerAsync(
            int? customerId)
        {
            var orders =
                await _orderRepo.GetByCustomerAsync(customerId);

            return orders.Select(order => MapToDTO(order)).ToList();
        }

        // Retrieve ONE PAGE of a customer's orders and convert them into DTOs (User Story 3).
        public async Task<PagedResultDTO<OrderDTO>> GetPagedByCustomerAsync(
            int customerId, int page, int pageSize)
        {
            var (orders, totalCount) =
                await _orderRepo.GetPagedByCustomerAsync(customerId, page, pageSize);

            return new PagedResultDTO<OrderDTO>
            {
                Items = orders.Select(order => MapToDTO(order)).ToList(),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,

                // Round up: 103 orders at 5 per page = 21 pages.
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        // Reuse this mapping so all methods return the same fields.
        private OrderDTO MapToDTO(Order order)
        {
            return new OrderDTO
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                SalespersonPersonId = order.SalespersonPersonId,
                OrderDate = order.OrderDate,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                CustomerPurchaseOrderNumber =
                    order.CustomerPurchaseOrderNumber,

                // Convert each related order line into a DTO.
                OrderLines = order.OrderLines.Select(line =>
                    new OrderLineDTO
                    {
                        OrderLineId = line.OrderLineId,
                        OrderId = line.OrderId,
                        Description = line.Description,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice
                    }).ToList()
            };
        }
    }
}