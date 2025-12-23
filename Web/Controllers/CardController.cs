using Application.Dtos.Cards;
using Application.Interfaces.Cards;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardController : ControllerBase
    {
        private readonly ICardService _cardService;

        public CardController(ICardService cardService)
        {
            _cardService = cardService;
        }

        [HttpGet("{cardId}")]
        public async Task<ActionResult<CardResponseDto>> GetById(Guid cardId)
        {
            var card = await _cardService.GetByIdAsync(cardId);

            if (card == null)
                return NotFound();

            return Ok(card);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CardListDto>>> GetAll()
        {
            var cards = await _cardService.GetAllAsync();
            return Ok(cards);
        }

        [HttpPost]
        public async Task<ActionResult<CardResponseDto>> Create(CreateCardDto createCardDto)
        {
            try
            {
                var createdCard = await _cardService.CreateAsync(createCardDto);
                return CreatedAtAction(nameof(GetById), new { cardId = createdCard.CardId }, createdCard);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{cardId}")]
        public async Task<ActionResult<CardResponseDto>> Update(Guid cardId, UpdateCardDto updateCardDto)
        {
            try
            {
                updateCardDto.CardId = cardId;
                var updatedCard = await _cardService.UpdateAsync(updateCardDto);
                return Ok(updatedCard);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{cardId}")]
        public async Task<IActionResult> Delete(Guid cardId)
        {
            var result = await _cardService.DeleteAsync(cardId);

            if (result)
                return Ok("Card deleted successfully");

            return NotFound("Card not found");
        }
    }
}
