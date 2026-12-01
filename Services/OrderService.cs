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

        //  copy a previous order into a new order.Prices, tax rate, and package type come from the original lines.
        // The customer may change quantities, and set a new PO number.
        public async Task<OrderDTO> ReorderAsync(ReorderRequestDTO request)
        {
            if (request.Lines == null || request.Lines.Count == 0)
            {
                throw new ArgumentException("At least one order line is required.");
            }

            var source = await _orderRepo.GetByIdAsync(request.SourceOrderId);

            if (source == null)
            {
                throw new KeyNotFoundException(
                    $"Order {request.SourceOrderId} was not found.");
            }

            var today = DateOnly.FromDateTime(DateTime.Today);

            var newOrder = new Order
            {
                CustomerId = source.CustomerId,
                SalespersonPersonId = source.SalespersonPersonId,
                ContactPersonId = source.ContactPersonId,
                OrderDate = today,
                ExpectedDeliveryDate = today.AddDays(1),
                CustomerPurchaseOrderNumber = request.CustomerPurchaseOrderNumber,
                IsUndersupplyBackordered = source.IsUndersupplyBackordered,
                Comments = source.Comments,
                DeliveryInstructions = source.DeliveryInstructions,
                LastEditedBy = source.LastEditedBy,
                LastEditedWhen = DateTime.Now
            };

            foreach (var requested in request.Lines)
            {
                if (requested.Quantity < 1)
                {
                    throw new ArgumentException("Quantity must be at least 1.");
                }

                var sourceLine = source.OrderLines
                    .FirstOrDefault(line => line.StockItemId == requested.StockItemId);

                if (sourceLine == null)
                {
                    throw new ArgumentException(
                        $"Stock item {requested.StockItemId} is not on order {source.OrderId}.");
                }

                newOrder.OrderLines.Add(new OrderLine
                {
                    StockItemId = sourceLine.StockItemId,
                    Description = sourceLine.Description,
                    PackageTypeId = sourceLine.PackageTypeId,
                    Quantity = requested.Quantity,
                    UnitPrice = sourceLine.UnitPrice,
                    TaxRate = sourceLine.TaxRate,
                    PickedQuantity = 0,
                    LastEditedBy = sourceLine.LastEditedBy,
                    LastEditedWhen = DateTime.Now
                });
            }

            var saved = await _orderRepo.AddAsync(newOrder);

            return MapToDTO(saved);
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
                        StockItemId = line.StockItemId,
                        Description = line.Description,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice
                    }).ToList()
            };
        }
    }
}