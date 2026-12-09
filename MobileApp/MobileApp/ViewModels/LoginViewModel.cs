using MobileApp.Services;

namespace MobileApp.ViewModels
{
	public class LoginViewModel : BaseViewModel
	{
		private readonly IApiService _apiService;
		private readonly INavigationService _navigationService;
		private readonly IUserDialogService _userDialogService;

		private string _username;
		public string Username
		{
			get => _username;
			set
			{
				_username = value;
				OnPropertyChanged();
			}
		}

		private string _password; 
		public string Password
		{
			get => _password;
			set
			{
				_password = value;
				OnPropertyChanged();
			}
		}

		public Command LoginCommand { get; }
		public Command RegisterCommand { get; }

		public LoginViewModel(ApiService apiService, INavigationService navigationService, IUserDialogService userDialogService)
		{
			_apiService = apiService;
            _navigationService = navigationService;
            _userDialogService = userDialogService;

            LoginCommand = new Command(async () => await ExeLoginAsync());
			RegisterCommand = new Command(async () => await ExeRegisterAsync());
		}

		public void ClearFields()
		{
			Username = string.Empty;
			Password = string.Empty;
		}

		private async Task ExeLoginAsync()
		{
			if (IsBusy)
				return;

			if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
			{
				await _userDialogService.ShowUserMessage("Fehler", "Bitte alle Felder ausfüllen");
				return;
			}

			IsBusy = true;

			try
			{
				var loginResponse = await _apiService.LoginUserAsync(Username, Password);

				if (loginResponse)
				{
					await _userDialogService.ShowUserMessage("Erfolg", "Login erfolgreich");

					await _navigationService.NavigateToPageAsync("TabPage");
				}
				else
				{
					await _userDialogService.ShowUserMessage("Fehler", "Login nicht erfolgreich");
				}
			}
			catch (Exception ex)
			{
				await _userDialogService.ShowUserMessage("Fehler", ex.Message);
			}
			finally
			{
				IsBusy = false;
			}
		}

		private async Task ExeRegisterAsync()
		{
			if (IsBusy)
				return;

			if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
			{
				await _userDialogService.ShowUserMessage("Fehler", "nicht alle erforderlichen Felder ausgefüllt");
				return;
			}

			IsBusy = true;

			try
			{
				var isSuccess = await _apiService.RegisterNewUserAsync(Username, Password);

				if (isSuccess)
				{
					await _userDialogService.ShowUserMessage("Erfolg", "Registrierung erfolgreich");
                }
				else
				{
					await _userDialogService.ShowUserMessage("Fehler", "Registrierung fehlgeschlagen");
				}
			}
			catch (Exception ex)
			{
				await _userDialogService.ShowUserMessage("Fehler", ex.Message);
			}
			finally
			{
				IsBusy = false;
			}
		}
	}
}

