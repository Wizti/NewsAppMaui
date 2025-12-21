using System.Text.Json.Serialization;

namespace NewsAppMaui.Models
{
    public class NewsResponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("limit")]
        public int? Limit { get; set; }

        [JsonPropertyName("page")]
        public int? Page { get; set; }

        [JsonPropertyName("has_next_pages")]
        public bool? HasNextPages { get; set; }

        [JsonPropertyName("results")]
        public List<NewsArticle> NewsArticles { get; set; } = new();
    }
}
