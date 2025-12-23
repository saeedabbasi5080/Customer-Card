using Domain.Entity;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Cards
{
    public class CreateCardDto
    {
        
        public Guid CustomerId { get; set; }
        public string CardNumber { get; set; } = string.Empty;
        public CardType CardType { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string CVV2 { get; set; } = string.Empty;
        public CardStatus CardStatus { get; set; }
        public decimal DailyLimit { get; set; }
        public decimal MonthlyLimit { get; set; }
        public decimal Balance { get; set; }
        public bool IsInternational { get; set; }
        public string PIN { get; set; } = string.Empty;

    }
}
