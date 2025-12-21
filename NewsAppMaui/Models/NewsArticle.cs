using System.Text.Json.Serialization;

namespace NewsAppMaui.Models
{
    public class NewsArticle
    {
        [JsonPropertyName("id")]
        public object Id { get; set; } = default!;

        [JsonPropertyName("href")]
        public string Href { get; set; } = string.Empty;

        [JsonPropertyName("published_at")]
        public DateTime? PublishedAt { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("body")]
        public string Body { get; set; } = string.Empty;

        [JsonPropertyName("language")]
        public string Language { get; set; } = string.Empty;

        [JsonPropertyName("image")]
        public string Image { get; set; } = string.Empty;

        [JsonPropertyName("source")]
        public NewsSource Source { get; set; } = new();

        [JsonPropertyName("author")]
        public NewsAuthor? Author { get; set; }
    }
}
