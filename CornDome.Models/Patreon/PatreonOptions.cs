namespace CornDome.Models.Patreon
{
    public class PatreonOptions
    {
        public string ClientId { get; set; } = "";
        public string ClientSecret { get; set; } = "";
        public string RedirectUri { get; set; } = "";
        public string CampaignId { get; set; } = "";

        public Dictionary<string, string> TierRoles { get; set; } = [];
    }
}
