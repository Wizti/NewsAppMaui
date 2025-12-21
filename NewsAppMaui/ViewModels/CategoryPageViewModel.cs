using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewsAppMaui.Models;
using System.Collections.ObjectModel;

namespace NewsAppMaui.ViewModels
{
    public partial class CategoryPageViewModel : BaseViewModel
    {
        public ObservableCollection<CategoryItem> Categories { get; } = new()
        {
            new() { Name = "Allt", Id = "" },
            new() { Name = "Ekonomi", Id = "medtop:04000000" },
            new() { Name = "Teknik & Vetenskap", Id = "medtop:13000000" },
            new() { Name = "Sport", Id = "medtop:15000000" },
            new() { Name = "Nöje", Id = "medtop:01000000" },
            new() { Name = "Hälsa", Id = "medtop:07000000" },
            new() { Name = "Väder", Id = "medtop:17000000" },
            new() { Name = "Samhälle", Id = "medtop:14000000" },
            new() { Name = "Arbete", Id = "medtop:09000000" },
        };

        [ObservableProperty]
        private string selectedCategory = "All";

        [RelayCommand]
        private async Task SelectCategory(CategoryItem category)
        {
            if (category is null)
                return;

            SelectedCategory = category.Name;

            await Shell.Current.GoToAsync("..", true, new Dictionary<string, object>
            {
                { "CategoryId", category.Id },
                { "CategoryName", category.Name }
            });

        }
    }
}
