
using Domain.Enums;

namespace Application.Dtos.Cards
{
    public class UpdateCardDto
    {
        public Guid CardId { get; set; }
        public CardStatus CardStatus { get; set; }
        public decimal DailyLimit { get; set; }
        public decimal MonthlyLimit { get; set; }
        public bool IsInternational { get; set; }

        public string PIN { get; set; } = string.Empty;
    }
}
