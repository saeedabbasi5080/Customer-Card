using Application.Dtos.Customers;
using PresenApplicationtation.Dtos.Customers;

namespace Application.Interfaces.Customers
{
    public interface ICustomerService
    {
        Task<CustomerResponseDto?> GetByIdAsync(Guid customerId);
        Task<IEnumerable<CustomerListDto>> GetAllAsync();
        Task<CustomerResponseDto> AddAsync(CreateCustomerDto createCustomerDto);
        Task<CustomerResponseDto> UpdateAsync(UpdateCustomerDto updateCustomerDto);
        Task<bool> DeleteAsync(Guid customerId);


    }
}
