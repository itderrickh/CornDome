using CornDome.Models.Cards;

namespace CornDome.Common.Repository
{
    public interface IDarklandsCardRepository
    {
        Task<IList<DarklandsCard>> GetAll(int limit, int offset);
        Task<int> GetCount();
        Task<IList<DarklandsOverlord>> GetAllOverlords();
        Task<IList<DarklandsCardType>> GetAllCardTypes();

        // Darklands Cards
        Task<DarklandsCard> GetDarklandsCard(int id);
        Task<IList<DarklandsCard>> GetDarklandsCards();
        Task<DarklandsCard> AddDarklandsCard(DarklandsCard card);
        Task<DarklandsCard> EditDarklandsCard(DarklandsCard card);
        Task<bool> DeleteDarklandsCard(int id);

        // Darklands Card Types
        Task<DarklandsCardType> GetDarklandsCardType(int id);
        Task<IList<DarklandsCardType>> GetDarklandsCardTypes();
        Task<DarklandsCardType> AddDarklandsCardType(DarklandsCardType cardType);
        Task<DarklandsCardType> EditDarklandsCardType(DarklandsCardType cardType);
        Task<bool> DeleteDarklandsCardType(int id);

        // Darklands Overlords
        Task<DarklandsOverlord> GetDarklandsOverlord(int id);
        Task<IList<DarklandsOverlord>> GetDarklandsOverlords();
        Task<DarklandsOverlord> AddDarklandsOverlord(DarklandsOverlord overlord);
        Task<DarklandsOverlord> EditDarklandsOverlord(DarklandsOverlord overlord);
        Task<bool> DeleteDarklandsOverlord(int id);

        Task<bool> AddDarklandsCardImage(DarklandsCardImage image);
        Task<bool> UpdateDarklandsCardImage(int cardId, string newImagePath, int cardImageTypeId);
        Task DeleteDarklandsCardImages(int cardId);
    }
}
