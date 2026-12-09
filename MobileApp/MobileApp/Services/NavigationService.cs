using System;
using Javax.Crypto.Interfaces;
using MobileApp.Views;
using MobileApp.ViewModels;

namespace MobileApp.Services
{
	public class NavigationService : INavigationService
	{
        private readonly IServiceProvider _serviceProvider;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public async Task NavigateToPageAsync(string pageKey)
        {
            try
            {
                Page page = pageKey switch
                {
                    "MainPage" => _serviceProvider.GetRequiredService<MainPage>(),
                    "MainPage2" => _serviceProvider.GetRequiredService<MainPage2>(),
                    "LoginPage" => _serviceProvider.GetRequiredService<LoginPage>(),
                    "TabPage" => _serviceProvider.GetRequiredService<TabPage>(),
                    _ => throw new ArgumentException($"Unbekannte Seite: {pageKey}")
                };

                await Application.Current.MainPage.Navigation.PushAsync(page);
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Fehler", $"Navigation zu '{pageKey}' fehlgeschlagen:\n{ex.Message}", "OK");
            }
        }

        public async Task GoBackAsync()
        {
            await Application.Current.MainPage.Navigation.PopAsync();
        }
	}
}

