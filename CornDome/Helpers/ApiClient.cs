using CornDome.Common;
using CornDome.Repository.Discord;

namespace CornDome.Helpers
{
    public class ApiClient(HttpClient httpClient, CardDweebConfiguration config) : IApiClient
    {
        public DiscordConfiguration GetDiscordConfiguration()
        {
            return config.DiscordClient;
        }

        public async Task<HttpClient> GetHttpClient()
        {
            return httpClient;
        }
    }
}
