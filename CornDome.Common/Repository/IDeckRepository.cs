using CornDome.Models.Cards;
using CornDome.Models.Main;

namespace CornDome.Common.Repository
{
    public interface IDeckRepository
    {
        bool IsPublic(int deckId);
        bool DoesUserHaveAccess(int deckId, int userId);
        Deck GetDeck(int deckId);

        bool AddDeck(Deck deck);
        int GetTotalUserDecks(int userId);
        List<Deck> GetUserDecks(int userId, int pageNumber, int pageSize, string sort = "newest");
        (int count, List<Deck> decks) GetPublicUsersDecks(int userId, int pageNumber, int pageSize, string sort = "newest");
        (int count, List<Deck> decks) GetAllVisibleDecks(string authorFilter, int? cardIdFilter, int pageNumber, int pageSize, string sort, List<LandscapeEnum> landscapes);
        bool ChangeDeckValue(int deckId, string deckString);
        bool ChangeDeckSettings(int deckId, DeckVisibility visibility, string description, int iconCardId, string deckName);
        bool DeleteDeck(int deckId);
        int AddView(int deckId);

        bool ToggleLike(int userId, int deckId);
        bool AddComment(int userId, int deckId, string commentText);
        List<DeckComment> GetComments(int deckId);
    }
}
