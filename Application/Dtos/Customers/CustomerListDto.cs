using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Customers
{
    public class CustomerListDto
    {
        public Guid CustomerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int NationalCode { get; set; } 
        public string PhoneNumber { get; set; } = string.Empty;
        public CustomerType CustomerType { get; set; }
        public AccountStatus AccountStatus { get; set; }
    }
}
