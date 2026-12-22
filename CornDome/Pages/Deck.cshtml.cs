using CornDome.Common.Repository;
using CornDome.Helpers;
using CornDome.Models;
using CornDome.Models.Cards;
using CornDome.Models.Main;
using CornDome.Models.Users;
using Microsoft.AspNetCore.Mvc;

namespace CornDome.Pages
{
    public class DeckModel(ICardRepository cardRepository, IDeckRepository deckRepository, IUserRepository userRepository, ICustomCardRepository customCardRepository, ILogEntryRepository logEntryRepository) : BasePageModel
    {
        public IEnumerable<Card> Cards { get; set; }
        public IEnumerable<CustomCard> CustomCards { get; set; }
        public QueryDeck QueryDeck { get; set; } = null;
        [BindProperty(Name = "id", SupportsGet = true)]
        public int? DeckId { get; set; }

        [BindProperty(Name = "gzdeck", SupportsGet = true)]
        public string GzDeck { get; set; }

        [BindProperty(Name = "deck", SupportsGet = true)]
        public string NonGZDeck { get; set; }

        public bool IsDbDeck { get; set; } = false;
        public bool IsMyDeck { get; set; } = false;
        [BindProperty]
        public string DeckName { get; set; }
        [BindProperty]
        public string Description { get; set; }
        [BindProperty]
        public DeckVisibility Visibility { get; set; }
        [BindProperty]
        public int IconCard { get; set; }
        public string Author { get; set; }
        public int AuthorId { get; set; }
        public UserIcon AuthorIcon { get; set; }

        public Deck DbDeck { get; set; }

        public async Task OnGet()
        {
            Cards = cardRepository.GetAll();
            CustomCards = await customCardRepository.GetAllPublic();

            try
            {
                await BuildDeckFromQuery();
            }
            catch (Exception ex)
            {
                var isLoggedIn = User.Identity.IsAuthenticated;
                User user = isLoggedIn ? await GetUser() : null;

                await logEntryRepository.InsertAsync(new LogEntry()
                {
                    Method = "OnGet",
                    StatusCode = 500,
                    UserName = user?.UserName,
                    RemoteIp = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    Timestamp = DateTime.UtcNow,
                    Path = "/Deck",
                    QueryString = HttpContext.Request.QueryString.ToString(),
                    UserAgent = HttpContext.Request.Headers.UserAgent,
                    Exception = $"Invalid input Gz: {GzDeck} Nongz: {NonGZDeck}, Id: {DeckId}, Referer: {HttpContext.Request.Headers.Referer}, Origin: {HttpContext.Request.Headers.Origin}\n\n {ex}"
                });
            }
        }

        private async Task BuildDeckFromQuery()
        {
            var isLoggedIn = User.Identity.IsAuthenticated;
            User user = isLoggedIn ? await GetUser() : null;
            if (DeckId.HasValue)
            {
                bool accessible;
                if (User.Identity.IsAuthenticated)
                {
                    accessible = deckRepository.DoesUserHaveAccess(DeckId.Value, user.Id);
                }
                else
                {
                    accessible = deckRepository.IsPublic(DeckId.Value);
                }

                if (accessible)
                {
                    Deck deck = deckRepository.GetDeck(DeckId.Value);
                    if (deck != null)
                    {
                        QueryDeck = QueryDeck.GetFromString(deck.DeckString, Cards, CustomCards);

                        if (isLoggedIn && deck.UserId == user.Id)
                        {
                            IsMyDeck = true;
                        }

                        var author = await userRepository.GetUserById(deck.UserId);

                        Description = deck.Description;
                        DeckName = deck.DeckName;
                        IconCard = deck.IconCardId;
                        Visibility = deck.Visibility;
                        Author = author.UserName;
                        AuthorIcon = IconHelper.GetUserIcon(author);
                        AuthorId = author.Id;
                        IsDbDeck = true;
                        DbDeck = deck;

                        if (!IsMyDeck)
                        { 
                            deckRepository.AddView(deck.Id);
                        }
                    }
                }
            }
            else if (!string.IsNullOrWhiteSpace(GzDeck))
            {
                QueryDeck = QueryDeck.GetDeckFromGzip(GzDeck, Cards, CustomCards);
            }
            else if (!string.IsNullOrWhiteSpace(NonGZDeck))
            {
                QueryDeck = QueryDeck.GetFromQuery(NonGZDeck, Cards, CustomCards);
            }
        }
    }
}
