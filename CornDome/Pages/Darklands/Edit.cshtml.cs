using CornDome.Common;
using CornDome.Common.Repository;
using CornDome.Helpers;
using CornDome.Models;
using CornDome.Models.Cards;
using CornDome.Models.Main;
using CornDome.Pages.CardManage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkiaSharp;

namespace CornDome.Pages.Darklands
{
    [Authorize(Policy = "cardManager")]
    public class EditModel(IDarklandsCardRepository repository, ILogEntryRepository logEntryRepository, CardDweebConfiguration config, ImageHandler imageHandler) : BasePageModel
    {
        [BindProperty]
        public int CardId { get; set; }

        [BindProperty]
        public DarklandsCard EditCard { get; set; } = new();

        [BindProperty]
        public IFormFile Image { get; set; }

        public IList<DarklandsCardType> CardTypes { get; set; } = [];
        public IList<DarklandsOverlord> Overlords { get; set; } = [];

        public string OldImageUrl { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            CardId = id;

            var card = await repository.GetDarklandsCard(id);

            if (card == null)
                return NotFound();

            EditCard = card;

            await LoadOptions();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await ReloadPageData();
                return Page();
            }

            var loggedInUser = await GetUser();

            try
            {
                var existingCard = await repository.GetDarklandsCard(CardId);

                if (existingCard == null)
                    return NotFound();

                // Update card properties without replacing its navigation collections.
                existingCard.Name = EditCard.Name;
                existingCard.CardTypeId = EditCard.CardTypeId;
                existingCard.OverlordId = EditCard.OverlordId;
                existingCard.Ability = EditCard.Ability;
                existingCard.Attack = EditCard.Attack;
                existingCard.Defense = EditCard.Defense;

                await repository.EditDarklandsCard(existingCard);

                // Only replace images when a new image was uploaded.
                if (Image != null && Image.Length > 0)
                {
                    await UpdateImages(existingCard);
                }

                TempData["SuccessMessage"] = "Darklands card updated successfully.";

                return RedirectToPage("./Edit", new { id = CardId });
            }
            catch (Exception ex)
            {
                await logEntryRepository.InsertAsync(new LogEntry
                {
                    Timestamp = DateTime.Now,
                    Exception = ex.ToString(),
                    Method = "OnPost",
                    UserName = loggedInUser?.UserName
                });

                TempData["ErrorMessage"] = "There was an error updating the card.";

                await ReloadPageData();
                return Page();
            }
        }

        private async Task<bool> UpdateImages(DarklandsCard card)
        {
            var success = true;
            var addGuid = Guid.NewGuid();

            // Save the original uploaded image.
            await imageHandler.UploadImage(card.Name, Image);

            // Small image.
            var smallImagePath = await imageHandler.CreateResizedImage(Image, CardImageTypeEnum.Small, addGuid);
            if (!string.IsNullOrEmpty(smallImagePath))
            {
                success = success && await repository.UpdateDarklandsCardImage(card.Id, smallImagePath, (int)CardImageTypeEnum.Small);
            }
            else { success = false; }

            // Medium image.
            var mediumImagePath = await imageHandler.CreateResizedImage(Image, CardImageTypeEnum.Regular, addGuid);
            if (!string.IsNullOrEmpty(mediumImagePath))
            {
                success = success && await repository.UpdateDarklandsCardImage(card.Id, mediumImagePath, (int)CardImageTypeEnum.Regular);
            }
            else { success = false; }

            return success;
        }

        private async Task LoadOptions()
        {
            CardTypes = await repository.GetDarklandsCardTypes();
            Overlords = await repository.GetDarklandsOverlords();
        }

        private async Task ReloadPageData()
        {
            var card = await repository.GetDarklandsCard(CardId);

            EditCard = card;

            await LoadOptions();
        }
    }
}