

using Domain.Enums;

namespace PresenApplicationtation.Dtos.Customers
{
    public class UpdateCustomerDto
    {
        public Guid CustomerId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public AccountStatus AccountStatus { get; set; }
    }
}
