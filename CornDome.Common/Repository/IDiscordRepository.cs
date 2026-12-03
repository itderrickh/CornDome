using CornDome.Models.Play;
using CornDome.Models.Users;

namespace CornDome.Common.Repository
{
    public interface IDiscordRepository
    {
        Task<bool> IsUserInGuildAsync(DiscordConnection connection);
        Task<bool> AddDiscordConnection(DiscordConnection connection);
        Task<string> GetValidAccessTokenAsync(DiscordConnection connection);
        DiscordConnection GetDiscordConnection(int userId);
        Task<bool> RemoveDiscordConnection(DiscordConnection connection);

        Task<IEnumerable<PlayAvailability>> GetPlayAvailabilities(int userId);
        Task<bool> UpdatePlayAvailabilities(int userId, List<PlayAvailability> playAvailabilities);

        Task<PlayPreferences> GetPlayPreferences(int userId);
        Task<bool> UpdatePlayPreferences(PlayPreferences playPreferences);

        Task<IEnumerable<PlayPreferences>> GetAllActivePlayPreferences();
    }
}
