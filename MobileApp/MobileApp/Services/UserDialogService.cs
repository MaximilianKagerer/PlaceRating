using System;
namespace MobileApp.Services
{
	public class UserDialogService : IUserDialogService
	{
		public async Task ShowUserMessage(string title, string message)
		{
			await Application.Current.MainPage.DisplayAlert(title, message, "OK");
		}

		public async Task<bool> AskUserMessage(string title, string message)
		{
			return await Application.Current.MainPage.DisplayAlert(title, message, "Ja", "Nein");
		}
	}
}

