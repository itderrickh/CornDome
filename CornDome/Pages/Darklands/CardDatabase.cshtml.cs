using CornDome.Common.Repository;
using CornDome.Helpers;
using CornDome.Models;
using CornDome.Models.Cards;
using Microsoft.AspNetCore.Mvc;

namespace CornDome.Pages.Darklands
{
    public class DarklandsCardDatabaseModel(IDarklandsCardRepository darklandsRepository, AppFlagHelper appFlagHelper) : BasePageModel
    {
        public IList<DarklandsCard> Cards { get; set; } = [];
        public IList<DarklandsCardType> CardTypes { get; set; } = [];
        public IList<DarklandsOverlord> Overlords { get; set; } = [];

        public async Task<IActionResult> OnGetAsync()
        {
            if (!User.IsInRole("Admin") && !appFlagHelper.IsActive("EnableDarkLands"))
                return Forbid();

            Cards = await darklandsRepository.GetDarklandsCards();
            CardTypes = await darklandsRepository.GetDarklandsCardTypes();
            Overlords = await darklandsRepository.GetDarklandsOverlords();

            return Page();
        }
    }
}