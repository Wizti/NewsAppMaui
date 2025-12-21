using NewsAppMaui.ViewModels;

namespace NewsAppMaui
{
    public partial class MainPage : ContentPage
    {
        private readonly MainPageViewModel _mainPageViewModel;

        public MainPage(MainPageViewModel mainPageViewModel)
        {
            InitializeComponent();
            BindingContext = mainPageViewModel;
            _mainPageViewModel = mainPageViewModel;
        }  
        
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (_mainPageViewModel.LoadTopHeadLinesCommand.CanExecute(null))
            {
                await _mainPageViewModel.LoadTopHeadLinesCommand.ExecuteAsync(null);
            }            
        }
    }
}
