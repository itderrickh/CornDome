using CornDome.Models;
using CornDome.Models.Cards;
using CornDome.Models.Main.DailyCard;
using CornDome.Repository.Cards;
using CornDome.Repository.Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CornDome.Pages.Admin
{
    [Authorize(Policy = "admin")]
    public class DweebleManagementModel(IGameRepository gameRepository, ICardRepository cardRepository) : BasePageModel
    {
        public class DailyCardViewModel
        {
            public DailyCard DailyCard { get; set; } = null!;
            public DisplayCardModel Card { get; set; }
        }

        public List<DailyCardViewModel> DailyCards { get; set; } = [];

        [BindProperty]
        public int Id { get; set; }

        [BindProperty]
        public int CardId { get; set; }
        [BindProperty]
        public int NumberOfGuesses { get; set; }

        public async Task<IActionResult> OnPostGenerateDweeblesAsync()
        {
            await gameRepository.GenerateNextDweebles();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadDailyCards();
            return Page();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            try
            {
                await gameRepository.UpdateDweebleAsync(Id, CardId, NumberOfGuesses);
                TempData["Success"] = "Daily card updated successfully.";
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToPage();
        }

        private async Task LoadDailyCards()
        {
            var dailyCards = await gameRepository.GetAllDweebles();

            var threeDaysAgo = DateOnly.FromDateTime(DateTime.Now.AddDays(-3));
            var recentCards = dailyCards
                .Where(x => x.Date > threeDaysAgo);

            var cardIds = recentCards
                .Select(x => x.CardId)
                .Distinct()
                .ToList();

            var cards = cardRepository.GetCardsByIds(cardIds);

            var cardLookup = cards.ToDictionary(x => x.Id);

            DailyCards = recentCards.Select(dailyCard => new DailyCardViewModel
            {
                DailyCard = dailyCard,
                Card = new DisplayCardModel(cardLookup.GetValueOrDefault(dailyCard.CardId))
            }).ToList();
        }
    }
}
