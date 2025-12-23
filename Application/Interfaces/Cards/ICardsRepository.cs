using Domain.Entity;

namespace Application.Interfaces.Cards
{
    public interface ICardsRepository
    {
        Task<Card?> GetByIdAsync(Guid cardId);
        Task<IEnumerable<Card>> GetAllAsync();
        Task<Card> CreateAsync(Card card);
        Task<Card> UpdateAsync(Card card);
        Task<bool> DeleteAsync(Guid cardId);
    }
}
