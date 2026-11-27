using WWI.WebAPI.Data.DTOs;

namespace WWI.WebAPI.Services.Interfaces
{
    public interface ICustomerService
    {
       
            // Retrieve the customer data to return to the front end.
            Task<IEnumerable<CustomerDTO>> GetAllAsync();
        
    }
}
