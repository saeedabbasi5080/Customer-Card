using Domain.Entity;

namespace Application.Interfaces.Customers
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(Guid CustomerId);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer> CreateAsync(Customer customer);
        Task<Customer> UpdateAsync(Customer customer);
        Task<bool> DeleteAsync(Guid CustomerId);
    }
}
