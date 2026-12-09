using MobileApp.ViewModels;
namespace MobileApp.Views
{
    public partial class TabPage : ContentPage
    {
        private readonly TabPageViewModel _tabPageViewModel;

        public TabPage(TabPageViewModel viewModel)
        {
            InitializeComponent();
            _tabPageViewModel = viewModel;
            BindingContext = _tabPageViewModel;
        }

        private void OnMainPageClicked(object sender, EventArgs e) => ShowPage("MainPage");

        private void OnMainPage2Clicked(object sender, EventArgs e) => ShowPage("MainPage2");

        private void ShowPage(string pageKey)
        {
            var serviceProvider = App.Current.Handler.MauiContext.Services;

            ContentPage contentpage = pageKey switch
            {
                "MainPage" => serviceProvider.GetRequiredService<MainPage>(),
                "MainPage2" => serviceProvider.GetRequiredService<MainPage2>(),
                _ => throw new ArgumentException("Unbekannte Seite")
            };

            WelcomeMessage.IsVisible = false;

            TabContent.Content = contentpage.Content;
            TabContent.BindingContext = contentpage.BindingContext;

            _tabPageViewModel.CurrentTab = pageKey;
        }
    }
}

