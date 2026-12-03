using CornDome.Models.Cards;

namespace CornDome.Common.Repository
{
    public interface ICardRepository
    {
        IEnumerable<Card> GetAll();
        Task<int> GetCount();
        Task<IEnumerable<Card>> GetCards(int limit, int offset);
        Card GetCard(int id);
        IEnumerable<Card> GetCardsFromQuery(List<string> query);

        Card AddCard(Card card);
        bool UpdateCard(Card card);
        bool UpdateCardRulings(Card card);
        bool UpdateCardImage(int cardId, string newImagePath, int cardImageTypeId);
        bool AddCardImage(CardImage cardImage);
        bool DeleteCard(int cardId);

        List<CardSet> GetAllSets();
        List<Landscape> GetAllLandscapes();
        List<CardType> GetAllCardTypes();
        List<CardSet> GetSetsByIds(int[] ids);

        bool AddSet(CardSet cardSet);
        bool UpdateSet(CardSet cardSet);
        bool DeleteSet(int setId);

        Card GetCardOfTheDay(DateTime day);
        IQueryable<Card> DweebQuery(string query);
        List<Card> GetCardsByIds(List<int> ids);
    }
}
