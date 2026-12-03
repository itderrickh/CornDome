using System.Text.Json;
using System.Text.Json.Serialization;

namespace CornDome.Models.Patreon
{
    public class PatreonResource
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("type")]
        public string Type { get; set; } = "";

        [JsonPropertyName("attributes")]
        public Dictionary<string, JsonElement> Attributes { get; set; } = [];

        [JsonPropertyName("relationships")]
        public Dictionary<string, PatreonRelationship> Relationships { get; set; } = [];
    }
}
