using NewsAppMaui.Models;
using System.Net.Http.Json;

namespace NewsAppMaui.Services
{
    public class NewsApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private const string BaseUrl = "https://api.apitube.io/v1/news";

        public NewsApiClient(HttpClient httpClient, string apiKey)
        {
            _httpClient = httpClient;
            _apiKey = apiKey;
        }

        public async Task<NewsResponse?> SearchAsync(string? query)
        {
            var url = $"{BaseUrl}/everything?api_key={_apiKey}";

            if(!string.IsNullOrWhiteSpace(query))
            {
                url += $"&title={Uri.EscapeDataString(query)}";
            }

            var response = await _httpClient.GetAsync(url);

            if(!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"API-fel: {response.StatusCode}");
            }

            var content = await response.Content.ReadFromJsonAsync<NewsResponse>();
            return content;
        }

        public async Task<NewsResponse?> GetTopHeadLinesAsync(string countryCode = "se")
        {
            var url = $"{BaseUrl}/top-headlines?api_key={_apiKey}";

            if(!string.IsNullOrEmpty(countryCode))
            {
                url += $"&source.country.code={countryCode}";
            }

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"API-fel: {response.StatusCode}");
            }

            var content = await response.Content.ReadFromJsonAsync<NewsResponse>();            
            return content;
        }

        public async Task<NewsResponse?> GetEverythingByCategoryAsync(string categoryId, string countryCode)
        {
            var url = $"{BaseUrl}/everything?api_key={_apiKey}";

            if (!string.IsNullOrWhiteSpace(countryCode))
                url += $"&source.country.code={countryCode}";

            url += $"&category.id={Uri.EscapeDataString(categoryId)}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"API-fel: {response.StatusCode}");

            return await response.Content.ReadFromJsonAsync<NewsResponse>();
        }
    }
}
