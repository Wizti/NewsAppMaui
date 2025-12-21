using NewsAppMaui.ViewModels;

namespace NewsAppMaui;

public partial class ArticleDetailsPage : ContentPage
{
	public ArticleDetailsPage(ArticleDetailsViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }

	private async void OnBackTapped(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
    }

	private async void OnSwipedBack(object sender, SwipedEventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}
}