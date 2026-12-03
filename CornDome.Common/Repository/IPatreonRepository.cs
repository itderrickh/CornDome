using CornDome.Models.Patreon;
using CornDome.Models.Users;

namespace CornDome.Common.Repository
{
    public interface IPatreonRepository
    {
        string GetAuthorizationUrl(string state);
        Task<PatreonTokenResponse> ExchangeCodeAsync(string code);
        Task<PatreonIdentityResponse> GetIdentityAsync(string accessToken);
        Task<PatreonTokenResponse> RefreshTokenAsync(string refreshToken);
        Task<PatreonConnection> GetUserConnection(int userId);
    }
}
