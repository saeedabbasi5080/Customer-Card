

using Application.Dtos.Cards;
using Domain.Enums;

namespace Application.Dtos.Customers
{
    public class CustomerWithCardDto
    {
        public Guid CustomerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string NationalCode { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public CustomerType CustomerType { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public List<CardListDto> Cards { get; set; } = new List<CardListDto>();
    }
}
