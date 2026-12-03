using System.Text.Json.Serialization;

namespace CornDome.Models.Patreon
{
    public class PatreonIdentityResponse
    {
        [JsonPropertyName("data")]
        public PatreonResource Data { get; set; } = new();

        [JsonPropertyName("included")]
        public List<PatreonResource> Included { get; set; } = [];
    }
}
