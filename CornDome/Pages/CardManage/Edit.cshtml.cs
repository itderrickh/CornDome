using CornDome.Common.Repository;
using CornDome.Helpers;
using CornDome.Models;
using CornDome.Models.Cards;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CornDome.Pages.CardManage
{
    [Authorize(Policy = "cardManager")]
    public class EditModel(ICardRepository cardRepository, ImageHandler imageHandler) : BasePageModel
    {
        [BindProperty(Name = "id", SupportsGet = true)]
        public int CardId { get; set; }
        [BindProperty]
        public EditCard EditCard { get; set; }
        public List<CardSet> AllSets { get; set; }
        [BindProperty]
        public string SetIds { get; set; }

        public void OnGet()
        {
            AllSets = cardRepository.GetAllSets();
            var cardFound = cardRepository.GetCard(CardId);
            EditCard = new EditCard()
            {
                Name = cardFound.Name,
                TypeId = cardFound.TypeId,
                Ability = cardFound.Ability,
                LandscapeId = cardFound.LandscapeId,
                Cost = cardFound.Cost,
                Attack = cardFound.Attack,
                Defense = cardFound.Defense,
                Id = cardFound.Id,
                Rulings = cardFound.Rulings,
                FlavorText = cardFound.FlavorText,
                CardSets = [.. cardFound.CardSets],
                ImageUrl = cardFound.GetRegularImage
            };
        }

        public async Task<IActionResult> OnPost()
        {
            var isSuccess = false;
            var card = cardRepository.GetCard(CardId);

            if (card != null && card.Id == CardId)
            {
                var setsToUpdate = new List<CardSet>();

                if (SetIds != null)
                {
                    var setIds = SetIds.Split(',').Select(int.Parse).ToArray();
                    setsToUpdate = cardRepository.GetSetsByIds(setIds);
                }

                card.CardSets.Clear();

                card.Ability = EditCard.Ability;
                card.Attack = EditCard.Attack;
                card.TypeId = EditCard.TypeId;
                card.Name = EditCard.Name;
                card.Cost = EditCard.Cost;
                card.Defense = EditCard.Defense;
                card.LandscapeId = EditCard.LandscapeId;
                card.CardSets = setsToUpdate;
                card.Rulings = EditCard.Rulings;
                card.FlavorText = EditCard.FlavorText;

                isSuccess = cardRepository.UpdateCard(card);
            }

            if (!isSuccess)
            {
                TempData["ErrorMessage"] = "There was an issue saving the card.";
                return Page();
            }

            var imageUpdateSuccess = EditCard.Image == null || await UpdateImages(card);
            if (!imageUpdateSuccess)
            {
                TempData["ErrorMessage"] = "There was an issue saving the card images.";
                return Page();
            }

            EditCard = new EditCard()
            {
                Name = card.Name,
                TypeId = card.TypeId,
                Ability = card.Ability,
                LandscapeId = card.LandscapeId,
                Cost = card.Cost,
                Attack = card.Attack,
                Defense = card.Defense,
                Id = card.Id,
                ImageUrl = card.GetRegularImage,
                Rulings = card.Rulings,
                CardSets = [.. card.CardSets]
            };

            return RedirectToPage(new { id = CardId });
        }

        private async Task<bool> UpdateImages(Card card)
        {
            var success = true;
            var newId = Guid.NewGuid();
            await imageHandler.UploadImage(card.Name, EditCard.Image);

            var smallImagePath = await imageHandler.CreateResizedImage(EditCard.Image, CardImageTypeEnum.Small, newId);
            if (!string.IsNullOrEmpty(smallImagePath))
            {
                success = success && cardRepository.UpdateCardImage(card.Id, smallImagePath, (int)CardImageTypeEnum.Small);
            }
            else { success = false; }

            var regularImagePath = await imageHandler.CreateResizedImage(EditCard.Image, CardImageTypeEnum.Regular, newId);
            if (!string.IsNullOrEmpty(regularImagePath))
            {
                success = success && cardRepository.UpdateCardImage(card.Id, regularImagePath, (int)CardImageTypeEnum.Regular);
            }
            else { success = false; }

            return success;
        }
    }

    public class EditCard
    {
        public string Name { get; set; }
        public int TypeId { get; set; }
        public string Ability { get; set; }
        public List<CardSet> CardSets { get; set; }
        public int? LandscapeId { get; set; }
        public int? Cost { get; set; }
        public int? Attack { get; set; }
        public int? Defense { get; set; }
        public IFormFile Image { get; set; }
        public string ImageUrl { get; set; }
        public int Id { get; set; }
        public string Rulings { get; set; }
        public string FlavorText { get; set; }
    }
}
