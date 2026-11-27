using WWI.WebAPI.Models;

namespace WWI.WebAPI.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        // Retrieve all customers from the database.
        Task<IEnumerable<Customer>> GetAllAsync();
    }
}