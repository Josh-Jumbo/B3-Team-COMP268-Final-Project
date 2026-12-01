using System.ComponentModel.DataAnnotations;

namespace WWI.WebAPI.Data.DTOs
{
    public class ReorderRequestDTO
    {

        [Required]
        public int SourceOrderId { get; set; }

        // Column limit in the Orders table is 20 characters.
        [StringLength(20)]
        public string? CustomerPurchaseOrderNumber { get; set; }

        // At least one item must remain after the customer removes lines.
        [Required]
        [MinLength(1)]
        public List<ReorderLineDTO> Lines { get; set; } = new();
    }
    public class ReorderLineDTO
    {
        // Identifies the product; it must belong to the source order.
        public int StockItemId { get; set; }

        [Range(1, 100000)]
        public int Quantity { get; set; }
    }

}
