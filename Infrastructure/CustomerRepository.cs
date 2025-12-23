

using Application.Interfaces.Customers;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class CustomerRepository : ICustomerRepository
    {

        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context; 
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(Guid id)
        {
            return await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.CustomerId == id);
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            customer.CustomerId = Guid.NewGuid();
            customer.CreatedAt = DateTime.Now;
            customer.UpdatedAt = DateTime.Now;
            customer.RegistrationDate = DateTime.Now;

            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();

            return customer;

        }

        public async Task<Customer> UpdateAsync(Customer customer)
        {
            customer.UpdatedAt = DateTime.Now;

            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();

            return customer;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var customer = await _context.Customers
                .Where(u => u.CustomerId == id)
                .ExecuteDeleteAsync();

            return true;
        }
    }
}
