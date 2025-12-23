using Application.Dtos.Customers;
using Application.Interfaces.Customers;
using Domain.Entity;
using Domain.Enums;
using PresenApplicationtation.Dtos.Customers;



namespace Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerResponseDto?> GetByIdAsync(Guid customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);

            if (customer == null)
                return null;

            return new CustomerResponseDto
            {
                CustomerId = customer.CustomerId,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                NationalCode = customer.NationalCode,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                DateOfBirth = customer.DateOfBirth,
                Address = customer.Address,
                CustomerType = customer.CustomerType,
                AccountStatus = customer.AccountStatus,
                RegistrationDate = customer.RegistrationDate,
                CreatedAt = customer.CreatedAt,
                UpdatedAt = customer.UpdatedAt
            };
        }

        public async Task<IEnumerable<CustomerListDto>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();

            return customers.Select(customer => new CustomerListDto
            {
                CustomerId = customer.CustomerId,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                NationalCode = customer.NationalCode,
                PhoneNumber = customer.PhoneNumber,
                CustomerType = customer.CustomerType,
                AccountStatus = customer.AccountStatus
            }).ToList();
        }

        public async Task<CustomerResponseDto> AddAsync(CreateCustomerDto createCustomerDto)
        {
            var customer = new Customer
            {
                FirstName = createCustomerDto.FirstName,
                LastName = createCustomerDto.LastName,
                NationalCode = createCustomerDto.NationalCode,
                PhoneNumber = createCustomerDto.PhoneNumber,
                Email = createCustomerDto.Email,
                DateOfBirth = createCustomerDto.DateOfBirth,
                Address = createCustomerDto.Address,
                CustomerType = createCustomerDto.CustomerType,
                AccountStatus = AccountStatus.Active
            };

            var createdCustomer = await _customerRepository.CreateAsync(customer);

            return new CustomerResponseDto
            {
                CustomerId = createdCustomer.CustomerId,
                FirstName = createdCustomer.FirstName,
                LastName = createdCustomer.LastName,
                NationalCode = createdCustomer.NationalCode,
                PhoneNumber = createdCustomer.PhoneNumber,
                Email = createdCustomer.Email,
                DateOfBirth = createdCustomer.DateOfBirth,
                Address = createdCustomer.Address,
                CustomerType = createdCustomer.CustomerType,
                AccountStatus = createdCustomer.AccountStatus,
                RegistrationDate = createdCustomer.RegistrationDate,
                CreatedAt = createdCustomer.CreatedAt,
                UpdatedAt = createdCustomer.UpdatedAt
            };
        }

        public async Task<CustomerResponseDto> UpdateAsync(UpdateCustomerDto updateCustomerDto)
        {
            var existingCustomer = await _customerRepository.GetByIdAsync(updateCustomerDto.CustomerId);

            if (existingCustomer == null)
                throw new KeyNotFoundException($"Customer with ID {updateCustomerDto.CustomerId} not found");

            existingCustomer.PhoneNumber = updateCustomerDto.PhoneNumber;
            existingCustomer.Email = updateCustomerDto.Email;
            existingCustomer.Address = updateCustomerDto.Address;
            existingCustomer.AccountStatus = updateCustomerDto.AccountStatus;

            var updatedCustomer = await _customerRepository.UpdateAsync(existingCustomer);

            return new CustomerResponseDto
            {
                CustomerId = updatedCustomer.CustomerId,
                FirstName = updatedCustomer.FirstName,
                LastName = updatedCustomer.LastName,
                NationalCode = updatedCustomer.NationalCode,
                PhoneNumber = updatedCustomer.PhoneNumber,
                Email = updatedCustomer.Email,
                DateOfBirth = updatedCustomer.DateOfBirth,
                Address = updatedCustomer.Address,
                CustomerType = updatedCustomer.CustomerType,
                AccountStatus = updatedCustomer.AccountStatus,
                RegistrationDate = updatedCustomer.RegistrationDate,
                CreatedAt = updatedCustomer.CreatedAt,
                UpdatedAt = updatedCustomer.UpdatedAt
            };
        }

        public async Task<bool> DeleteAsync(Guid customerId)
        {
            return await _customerRepository.DeleteAsync(customerId);
        }
    }
}
