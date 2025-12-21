using System.Text.Json.Serialization;

namespace NewsAppMaui.Models
{
    public class NewsAuthor
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
