using Application.Interfaces.Cards;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Application.Interfaces.Cards;

namespace Infrastructure
{
    public class CardRepository : ICardsRepository
    {
        private readonly AppDbContext _context;

        public CardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Card>> GetAllAsync()
        {
            return await _context.Cards
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Card?> GetByIdAsync(Guid id)
        {
            return await _context.Cards
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.CardId == id);
        }

        public async Task<Card> CreateAsync(Card card)
        {
            card.CardId = Guid.NewGuid();
            card.CreatedAt = DateTime.Now;
            card.UpdatedAt = DateTime.Now;

            await _context.Cards.AddAsync(card);
            await _context.SaveChangesAsync();

            return card;
        }

        public async Task<Card> UpdateAsync(Card card)
        {
            card.UpdatedAt = DateTime.Now;

            _context.Cards.Add(card);
            await _context.SaveChangesAsync();

            return card;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var card = _context.Cards
                .Where(u => u.CardId == id)
                .ExecuteDeleteAsync();

            return true;
        }
    }
}
