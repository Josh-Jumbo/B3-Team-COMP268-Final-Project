namespace WWI.WebAPI.Data.DTOs
{
    public class CustomerDTO
    {
        
            public int CustomerId { get; set; }

            public string CustomerName { get; set; } = string.Empty;

            public string PhoneNumber { get; set; } = string.Empty;

            public string WebsiteUrl { get; set; } = string.Empty;

            public string DeliveryAddressLine1 { get; set; } = string.Empty;

            public string? DeliveryAddressLine2 { get; set; }

            public string PrimaryContact { get; set; } = string.Empty;

            public string? AlternateContact { get; set; }

            public string DeliveryCity { get; set; } = string.Empty;

            public string DeliveryMethod { get; set; } = string.Empty;
        
    }
}
