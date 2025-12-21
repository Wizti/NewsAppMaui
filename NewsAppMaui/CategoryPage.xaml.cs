using NewsAppMaui.ViewModels;

namespace NewsAppMaui;

public partial class CategoryPage : ContentPage
{
	public CategoryPage(CategoryPageViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}

	private async void OnBackTapped(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
    }
}