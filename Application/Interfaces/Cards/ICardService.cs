using Application.Dtos.Cards;


namespace Application.Interfaces.Cards
{
    public interface ICardService
    {
        Task<CardResponseDto?> GetByIdAsync(Guid cardId);
        Task<IEnumerable<CardListDto>> GetAllAsync();
        Task<CardResponseDto> CreateAsync(CreateCardDto createCardDto);
        Task<CardResponseDto> UpdateAsync(UpdateCardDto updateCardDto);
        Task<bool> DeleteAsync(Guid cardId);

    }
}
