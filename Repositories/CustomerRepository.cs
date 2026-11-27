using Microsoft.EntityFrameworkCore;
using WWI.WebAPI.Data;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;

namespace WWI.WebAPI.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly WideWorldContext _context;
        private readonly ILogger<CustomerRepository> _logger;

        public CustomerRepository(WideWorldContext context, ILogger<CustomerRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers
                // Load the primary contact person.
                .Include(customer => customer.PrimaryContactPerson)
                // Load the alternate contact person, if available.
                .Include(customer => customer.AlternateContactPerson)
                // Load the delivery city.
                .Include(customer => customer.DeliveryCity)
                // Load the delivery method.
                .Include(customer => customer.DeliveryMethod)
                // Arrange customers by ID, lowest first.
                .OrderBy(customer => customer.CustomerId)
                // Run the query and return a list.
                .ToListAsync();
        }
    }
}
