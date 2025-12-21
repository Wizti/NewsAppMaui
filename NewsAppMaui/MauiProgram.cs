using Microsoft.Extensions.Logging;
using NewsAppMaui.Services;
using NewsAppMaui.ViewModels;

namespace NewsAppMaui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });


            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddSingleton(sp =>
            {
                var httpClient = sp.GetRequiredService<HttpClient>();
                const string apiKey = "api_live_zTUQwLaILXK6aizleBuyzxVMq9psSiJs02Qe4IicEjzP2U";
                return new NewsApiClient(httpClient, apiKey);
            });

            builder.Services.AddSingleton<AppShell>();
            // Register pages and viewmodels
            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<ArticleDetailsViewModel>();
            builder.Services.AddTransient<ArticleDetailsPage>();
            builder.Services.AddTransient<CategoryPageViewModel>();
            builder.Services.AddTransient<CategoryPage>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
