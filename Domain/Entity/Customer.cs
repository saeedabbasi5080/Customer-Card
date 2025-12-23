using Domain.Enums;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entity
{
    public class Customer
    {
        public Guid CustomerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int NationalCode { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public CustomerType CustomerType { get; set; } = CustomerType.individual;
        public AccountStatus AccountStatus { get; set; } = AccountStatus.Inactive;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }


        public List<Card> Cards { get; set; } = new List<Card>();
    }

}
