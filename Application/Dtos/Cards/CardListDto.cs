using Domain.Enums;
using System;

namespace Application.Dtos.Cards
{
    public class CardListDto
    {
        public Guid CardId { get; set; }
        public string CardNumber { get; set; } = string.Empty;
        public CardType CardType { get; set; }
        public CardStatus CardStatus { get; set; }
        public decimal Balance { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
