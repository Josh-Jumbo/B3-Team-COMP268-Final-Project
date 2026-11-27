using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepo;
        private readonly IPersonRepository _personRepo;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(ICustomerRepository customerRepo, IPersonRepository personRepo, ILogger<CustomerService> logger)
        {
            _customerRepo = customerRepo;
            _personRepo = personRepo;
            _logger = logger;
        }

        public async Task<IEnumerable<CustomerDTO>> GetAllAsync()
        {
            // Retrieve customers from the repository.
            var customers = await _customerRepo.GetAllAsync();

            // Convert each customer into a DTO.
            var customerDTOs = customers.Select(customer => new CustomerDTO
            {
                CustomerId = customer.CustomerId,
                CustomerName = customer.CustomerName,
                PhoneNumber = customer.PhoneNumber,
                WebsiteUrl = customer.WebsiteUrl,
                DeliveryAddressLine1 = customer.DeliveryAddressLine1,
                DeliveryAddressLine2 = customer.DeliveryAddressLine2,
                PrimaryContact = customer.PrimaryContactPerson.FullName,
                AlternateContact = customer.AlternateContactPerson?.FullName,
                DeliveryCity = customer.DeliveryCity.CityName,
                DeliveryMethod = customer.DeliveryMethod.DeliveryMethodName
            }).ToList();

            return customerDTOs;
        }
    }
}
