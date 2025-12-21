using System.Text.Json.Serialization;

namespace NewsAppMaui.Models
{
        public class NewsSource
        {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("domain")]
        public string Domain { get; set; } = string.Empty;

        [JsonPropertyName("homepage_url")]
        public string HomePageUrl { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("favicon")]
        public string Favicon { get; set; } = string.Empty;
    }
}
