using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewsAppMaui.Models;
using NewsAppMaui.Services;
using System.Collections.ObjectModel;

namespace NewsAppMaui.ViewModels
{
    [QueryProperty(nameof(SelectedCategory), "CategoryName")]
    [QueryProperty(nameof(SelectedCategoryId), "CategoryId")]
    public partial class MainPageViewModel : BaseViewModel
    {
        private readonly NewsApiClient _newsApiClient;

        public ObservableCollection<CountryItem> Countries { get; } = new()
        {
            new() { Code = "se", Name = "Sverige" },
            new() { Code = "no", Name = "Norge" },
            new() { Code = "dk", Name = "Danmark" },
            new() { Code = "fi", Name = "Finland" },
            new() { Code = "gb", Name = "Storbritannien" },
            new() { Code = "us", Name = "USA" },
            new() { Code = "de", Name = "Tyskland" },
            new() { Code = "fr", Name = "Frankrike" },
            new() { Code = "it", Name = "Italien" },
            new() { Code = "au", Name = "Australien" },
        };

        [ObservableProperty]
        private string selectedCategory = "All";
        [ObservableProperty]
        private string selectedCategoryId = "";

        [ObservableProperty]
        private string selectedCountryCode = "se";

        [ObservableProperty]
        private CountryItem? selectedCountry;

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private ObservableCollection<NewsArticle> articles = new();

        public MainPageViewModel(NewsApiClient newsApiClient)
        {
            _newsApiClient = newsApiClient;
            Title = "Nyhetsapp";

            SelectedCountry = Countries.FirstOrDefault(c => c.Code == "se");
        }

        partial void OnSelectedCountryChanged(CountryItem? value)
        {
            if (value is null) return;

            SelectedCountryCode = value.Code;

            if (LoadTopHeadLinesCommand?.CanExecute(null) == true && !IsBusy)
                LoadTopHeadLinesCommand.ExecuteAsync(null);
        }

        partial void OnSelectedCategoryChanged(string value)
        {
            if (LoadCategoryFeedCommand?.CanExecute(null) == true && !IsBusy)
                LoadCategoryFeedCommand.ExecuteAsync(null);
        }

        [RelayCommand]
        private async Task GotoDetail(NewsArticle article)
        {
            if (article == null)
                return;
            var navigationParameter = new Dictionary<string, object>
            {
                { "Article", article }
            };
            await Shell.Current.GoToAsync(nameof(ArticleDetailsPage), true, navigationParameter);
        }

        [RelayCommand]
        private async Task GoToCategories()
        {
            await Shell.Current.GoToAsync(nameof(CategoryPage));
        }

        [RelayCommand]
        private async Task Search()
        {
            ErrorMessage = string.Empty;
            SelectedCategoryId = "";
            SelectedCategory = "All";

            try
            {
                IsBusy = true;
                Articles.Clear();

                var response = await _newsApiClient.SearchAsync(SearchText);
                if (response == null || response.NewsArticles.Count == 0)
                {
                    ErrorMessage = "Inga nyheter hittades.";
                    return;
                }

                foreach (var article in response.NewsArticles)
                {
                    Articles.Add(article);
                }

            }
            catch (Exception ex)
            {
                ErrorMessage = $"Kunde inte hämta nyheter {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task LoadTopHeadLines()
        {
            if (IsBusy)
                return;

            ErrorMessage = string.Empty;

            try
            {
                IsBusy = true;
                Articles.Clear();

                var response = await _newsApiClient.GetTopHeadLinesAsync(SelectedCountryCode);

                if (response == null || response.NewsArticles.Count == 0)
                {
                    ErrorMessage = "Inga toppnyheter hittades.";
                    return;
                }

                foreach (var article in response.NewsArticles)
                {
                    Articles.Add(article);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Kunde inte hämta toppnyheter {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task LoadCategoryFeed()
        {
            if (IsBusy) return;

            ErrorMessage = string.Empty;

            try
            {
                IsBusy = true;
                Articles.Clear();

                NewsResponse? response;

                if (string.IsNullOrWhiteSpace(SelectedCategoryId))
                {
                    response = await _newsApiClient.GetTopHeadLinesAsync(SelectedCountryCode);
                }
                else
                {
                    response = await _newsApiClient.GetEverythingByCategoryAsync(SelectedCategoryId, SelectedCountryCode);
                }

                if (response == null || response.NewsArticles.Count == 0)
                {
                    ErrorMessage = "Inga nyheter hittades för vald kategori.";
                    return;
                }

                foreach (var a in response.NewsArticles)
                    Articles.Add(a);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Kunde inte hämta nyheter: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
