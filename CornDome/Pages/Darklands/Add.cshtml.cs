using CornDome.Common;
using CornDome.Common.Repository;
using CornDome.Helpers;
using CornDome.Models;
using CornDome.Models.Cards;
using CornDome.Models.Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CornDome.Pages.Darklands
{
    [Authorize(Policy = "cardManager")]
    public class AddModel(IDarklandsCardRepository repository, ILogEntryRepository logEntryRepository, CardDweebConfiguration config, ImageHandler imageHandler) : BasePageModel
    {
        [BindProperty]
        public DarklandsCard AddCard { get; set; } = new();

        [BindProperty]
        public IFormFile Image { get; set; }

        public IList<DarklandsCardType> CardTypes { get; set; } = [];
        public IList<DarklandsOverlord> Overlords { get; set; } = [];

        public async Task OnGetAsync()
        {
            await LoadOptions();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Image == null || Image.Length == 0)
            {
                ModelState.AddModelError(nameof(Image), "Please select an image.");
            }

            if (!ModelState.IsValid)
            {
                await LoadOptions();
                return Page();
            }

            var loggedInUser = await GetUser();

            try
            {
                // Resolve the related entities from the database.
                AddCard.CardType = (await repository.GetDarklandsCardTypes())
                    .FirstOrDefault(x => x.Id == AddCard.CardTypeId)!;

                AddCard.Images = [];
                AddCard.Overlord = null;
                AddCard.CardType = null;

                var addedCard = await repository.AddDarklandsCard(AddCard) ?? throw new InvalidOperationException(
                        $"Error inserting Darklands card {AddCard.Name}.");

                await UpdateImages(addedCard);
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

                ModelState.AddModelError(
                    string.Empty,
                    "There was an error adding the card. Check the error logs.");

                await LoadOptions();
                return Page();
            }

            return RedirectToPage("./Manage");
        }

        private async Task<bool> UpdateImages(DarklandsCard card)
        {
            var success = true;
            var addGuid = Guid.NewGuid();

            // Save the original uploaded image.
            await imageHandler.UploadImage(AddCard.Name, Image);

            // Small image.
            var smallImagePath = await imageHandler.CreateResizedImage(Image, CardImageTypeEnum.Small, addGuid);
            if (!string.IsNullOrEmpty(smallImagePath))
            {
                success = success && await repository.AddDarklandsCardImage(new DarklandsCardImage
                {
                    CardId = card.Id,
                    CardImageTypeId = (int)CardImageTypeEnum.Small,
                    ImageUrl = smallImagePath
                });
            }
            else { success = false; }

            // Medium image.
            var mediumImagePath = await imageHandler.CreateResizedImage(Image, CardImageTypeEnum.Regular, addGuid);
            if (!string.IsNullOrEmpty(mediumImagePath))
            {
                success = success && await repository.AddDarklandsCardImage(new DarklandsCardImage
                {
                    CardId = card.Id,
                    CardImageTypeId = (int)CardImageTypeEnum.Regular,
                    ImageUrl = mediumImagePath
                });
            }
            else { success = false; }

            return success;
        }

        private async Task LoadOptions()
        {
            CardTypes = await repository.GetDarklandsCardTypes();
            Overlords = await repository.GetDarklandsOverlords();
        }
    }
}