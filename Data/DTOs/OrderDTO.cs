namespace WWI.WebAPI.Data.DTOs
{
    public class OrderDTO
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int SalespersonPersonId { get; set; }
        public DateOnly OrderDate { get; set; }
        public DateOnly ExpectedDeliveryDate { get; set; }
        public string? CustomerPurchaseOrderNumber { get; set; }

        public ICollection<OrderLineDTO> OrderLines { get; set; }
            = new List<OrderLineDTO>();
    }
}
