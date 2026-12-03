using CornDome.Helpers;
using CornDome.Models;
using CornDome.Models.Cards;
using CornDome.Models.Main;
using CornDome.Models.Users;
using CornDome.Repository.Cards;
using CornDome.Repository.Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SkiaSharp;

namespace CornDome.Pages.CardManage
{
    [Authorize(Policy = "cardManager")]
    public class AddModel(ICardRepository cardRepository, ILogEntryRepository logEntryRepository, ImageHandler imageHandler) : BasePageModel
    {
        [BindProperty]
        public AddCard AddCard { get; set; } = new();

        public List<CardSet> AllSets { get; set; }
        public User LoggedInUser { get; set; }

        public void OnGet()
        {
            AllSets = cardRepository.GetAllSets();
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            LoggedInUser = await GetUser();

            var setIds = AddCard.SetIds?.Split(',').Select(int.Parse).ToArray();
            var sets = cardRepository.GetSetsByIds(setIds);
            var card = new Card() {
                IsCustomCard = AddCard.IsCustomCard,
                Ability = AddCard.Ability,
                Attack = AddCard.Attack,
                Defense = AddCard.Defense,
                CardSets = sets,
                TypeId = AddCard.TypeId,
                LandscapeId = AddCard.LandscapeId,
                Cost = AddCard.Cost,
                Name = AddCard.Name
            };

            var addedCard = cardRepository.AddCard(card);
            if (addedCard == null)
            { 
                await logEntryRepository.InsertAsync(new LogEntry()
                {
                    Timestamp = DateTime.Now,
                    Exception = $"Error inserting card {AddCard?.Name} {JsonConvert.SerializeObject(card)}",
                    Method = "OnPost",
                    UserName = LoggedInUser?.UserName
                });

                TempData["Error Message"] = "Error creating card";
                return Page();
            }

            // Save the base image
            await imageHandler.UploadImage(addedCard, AddCard.Image);

            var newId = Guid.NewGuid();

            var addedSmallSuccess = await CreateSmallImage(card, AddCard.Image, newId);
            if (!addedSmallSuccess)
            {
                TempData["Error Message"] = "Error creating small image";
                return Page();
            }

            var addedStandardSuccess = await CreateStandardizedImage(card, AddCard.Image, newId);
            if (!addedStandardSuccess)
            {
                TempData["Error Message"] = "Error creating standardized image";
                return Page();
            }

            return RedirectToPage("/CardManage/Index");
        }

        private async Task<bool> CreateSmallImage(Card card, IFormFile file, Guid guid)
        {
            var size = CardImageTypeEnum.Small;
            var path = await imageHandler.CreateResizedImage(file, size, guid);
            if (path != null)
            {
                var cardImageOptimized = new CardImage()
                {
                    CardImageTypeId = (int)CardImageTypeEnum.Small,
                    ImageUrl = path,
                    CardId = card.Id
                };
                return cardRepository.AddCardImage(cardImageOptimized);
            }
            else
            {
                await logEntryRepository.InsertAsync(new LogEntry()
                {
                    Timestamp = DateTime.Now,
                    Exception = $"Error inserting {size} card {card?.Name}",
                    Method = "OnPost",
                    UserName = LoggedInUser?.UserName
                });
                return false;
            }
        }

        private async Task<bool> CreateStandardizedImage(Card card, IFormFile file, Guid guid)
        {
            var size = CardImageTypeEnum.Regular;
            var path = await imageHandler.CreateResizedImage(file, size, guid);
            if (path != null)
            {
                var cardImageOptimized = new CardImage()
                {
                    CardImageTypeId = (int)size,
                    ImageUrl = path,
                    CardId = card.Id
                };
                return cardRepository.AddCardImage(cardImageOptimized);
            }
            else
            {
                await logEntryRepository.InsertAsync(new LogEntry()
                {
                    Timestamp = DateTime.Now,
                    Exception = $"Error inserting {size} card {AddCard?.Name}",
                    Method = "OnPost",
                    UserName = LoggedInUser?.UserName
                });
                return false;
            }
        }
    }


    public class AddCard
    {
        public bool IsCustomCard { get; set; }
        public string Name { get; set; }
        public int TypeId { get; set; }
        public string Ability { get; set; }
        public string SetIds { get; set; }
        public int? LandscapeId { get; set; }
        public int? Cost { get; set; }
        public int? Attack { get; set; }
        public int? Defense { get; set; }
        public IFormFile Image { get; set; }
        public string ImageUrl { get; set; }
    }
}
