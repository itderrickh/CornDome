using CornDome.Models.Cards;
using CornDome.Models.Main.DailyCard;

namespace CornDome.Common.Repository
{
    public interface IGameRepository
    {
        Task<DailyCard> GetTodayCardAsync();
        Task<DailyCardGame> GetDailyCardGameAsync(string playerKey);
        Task AddGame(DailyCardGame game, string playerKey);
        Task UpdateGameAttributeGuess(DailyCardGame game, Card card, string guess, string answer, string key, int maxMistakes);
        Task UpdateGameLetterGuess(DailyCardGame game, Card card, string guess, int maxMistakes);
        Task UpdateGameNameGuess(DailyCardGame game, Card card, string guess, int maxMistakes);
        Task<IList<DailyCardGame>> GetSuccessfulDweeblesToday();
        Task<List<DailyCardGame>> GetAllTimeDweebles();
        Task<List<DailyCardGame>> GetMonthlyDweebles();
        Task MigrateGuestGame(DailyCardGame game, string newId);
        Task GenerateNextDweebles();
        Task<List<DailyCard>> GetAllDweebles();
        Task UpdateDweebleAsync(int id, int cardId, int numberOfGuesses);
    }
}
