using System.Text.Json;
using System.Text.Json.Serialization;

namespace CornDome.Models.Patreon
{
    public class PatreonRelationship
    {
        [JsonPropertyName("data")]
        public JsonElement Data { get; set; }
    }
}
