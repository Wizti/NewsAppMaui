using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewsAppMaui.Models;

namespace NewsAppMaui.ViewModels
{
    [QueryProperty(nameof(Article), "Article")]
    public partial class ArticleDetailsViewModel : BaseViewModel
    {
        [ObservableProperty]
        private NewsArticle? article;

        public ArticleDetailsViewModel()
        {
            
        }

        [RelayCommand]
        private async Task OpenInBrowser()
        {
            var href = Article?.Href;

            if (href is null || string.IsNullOrWhiteSpace(href))
                return;

            if (!Uri.TryCreate(href, UriKind.Absolute, out var uri))
            {
                await Shell.Current.DisplayAlert("Fel", $"Ogiltig länk:\n{href}", "OK");
                return;
            }

            await Launcher.Default.OpenAsync(Article.Href);
        }
    }
}
