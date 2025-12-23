
using Application.Dtos.Cards;
using Application.Interfaces.Cards;
using Domain.Entity;


namespace Application.Service
{
    public class CardService : ICardService
    {
        private readonly ICardsRepository _cardRepository;

        public CardService(ICardsRepository cardsRepository)
        {
            _cardRepository = cardsRepository;
        }

        public async Task<IEnumerable<CardListDto>> GetAllAsync()
        {
            var cards = await _cardRepository.GetAllAsync();

            return cards.Select(card => new CardListDto
            {
                CardId = card.CardId,
                CardNumber = card.CardNumber,
                CardType = card.CardType,
                CardStatus = card.CardStatus,
                Balance = card.Balance,
                ExpiryDate = card.ExpiryDate
            }).ToList();
        }

        public async Task<CardResponseDto?> GetByIdAsync(Guid cardId)
        {
            var card = await _cardRepository.GetByIdAsync(cardId);

            if (card == null)
                return null;

            return new CardResponseDto
            {
                CardId = card.CardId,
                CustomerId = card.CustomerId,
                CardNumber = card.CardNumber,
                CardType = card.CardType,
                IssueDate = card.IssueDate,
                ExpiryDate = card.ExpiryDate,
                CardStatus = card.CardStatus,
                DailyLimit = card.DailyLimit,
                MonthlyLimit = card.MonthlyLimit,
                Balance = card.Balance,
                IsInternational = card.IsInternational,
                CreatedAt = card.CreatedAt,
                UpdatedAt = card.UpdatedAt
            };
        }

        public async Task<CardResponseDto> CreateAsync(CreateCardDto createCardDto)
        {
            var card = new Card
            {
                CustomerId = createCardDto.CustomerId,
                CardNumber = createCardDto.CardNumber,
                CardType = createCardDto.CardType,
                IssueDate = createCardDto.IssueDate,
                ExpiryDate = createCardDto.ExpiryDate,
                CVV2 = createCardDto.CVV2,
                CardStatus = createCardDto.CardStatus,
                DailyLimit = createCardDto.DailyLimit,
                MonthlyLimit = createCardDto.MonthlyLimit,
                Balance = createCardDto.Balance,
                IsInternational = createCardDto.IsInternational,
                PIN = createCardDto.PIN
            };

            var createdCard = await _cardRepository.CreateAsync(card);

            return new CardResponseDto
            {
                CardId = createdCard.CardId,
                CustomerId = createdCard.CustomerId,
                CardNumber = createdCard.CardNumber,
                CardType = createdCard.CardType,
                IssueDate = createdCard.IssueDate,
                ExpiryDate = createdCard.ExpiryDate,
                CardStatus = createdCard.CardStatus,
                DailyLimit = createdCard.DailyLimit,
                MonthlyLimit = createdCard.MonthlyLimit,
                Balance = createdCard.Balance,
                IsInternational = createdCard.IsInternational,
                CreatedAt = createdCard.CreatedAt,
                UpdatedAt = createdCard.UpdatedAt
            };
        }

        public async Task<CardResponseDto> UpdateAsync(UpdateCardDto updateCardDto)
        {
            var existingCard = await _cardRepository.GetByIdAsync(updateCardDto.CardId);

            if (existingCard == null)
                throw new KeyNotFoundException($"Card with ID {updateCardDto.CardId} not found");

            existingCard.CardStatus = updateCardDto.CardStatus;
            existingCard.DailyLimit = updateCardDto.DailyLimit;
            existingCard.MonthlyLimit = updateCardDto.MonthlyLimit;
            existingCard.IsInternational = updateCardDto.IsInternational;
            existingCard.PIN = updateCardDto.PIN;

            var updatedCard = await _cardRepository.UpdateAsync(existingCard);

            return new CardResponseDto
            {
                CardId = updatedCard.CardId,
                CustomerId = updatedCard.CustomerId,
                CardNumber = updatedCard.CardNumber,
                CardType = updatedCard.CardType,
                IssueDate = updatedCard.IssueDate,
                ExpiryDate = updatedCard.ExpiryDate,
                CardStatus = updatedCard.CardStatus,
                DailyLimit = updatedCard.DailyLimit,
                MonthlyLimit = updatedCard.MonthlyLimit,
                Balance = updatedCard.Balance,
                IsInternational = updatedCard.IsInternational,
                CreatedAt = updatedCard.CreatedAt,
                UpdatedAt = updatedCard.UpdatedAt
            };
        }

        public async Task<bool> DeleteAsync(Guid cardId)
        {
            return await _cardRepository.DeleteAsync(cardId);
        }
    }

}
