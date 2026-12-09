using MobileApp.Services;
namespace MobileApp.ViewModels
{
	public class MainPageViewModel : BaseViewModel
	{
        private readonly IApiService _apiService;
		private readonly INavigationService _navigationService;
		private readonly IUserDialogService _userDialogService;

		private double? _latitude;
		public double? Latitude {
			get	=> _latitude;
			set
			{
				_latitude = value;
				OnPropertyChanged();
			}
		}
		private double? _longitude;
		public double? Longitude
		{
			get => _longitude;
			set
			{
				_longitude = value;
				OnPropertyChanged();
			}
		}
		private int? _radius;
		public int? Radius
		{
			get	=> _radius;
			set
			{
				_radius = value;
				OnPropertyChanged();
			}
		}

		private double? _averageRating;
		public double? AverageRating
		{
			get => _averageRating;
			set
			{
				_averageRating = value;
				OnPropertyChanged();
			}
		}

		public Command GetNearbyPlaces_Length { get; }
		public Command LogOutUser { get; }

        public MainPageViewModel(ApiService apiService, INavigationService navigationService, IUserDialogService userDialogService)
		{
            _apiService = apiService;
			_navigationService = navigationService;
			_userDialogService = userDialogService;

			GetNearbyPlaces_Length = new Command(async () => await ExeNearbyPlacesAsync());
			LogOutUser = new Command(async () => await ExeLogoutAsync());
		}

		public void ClearFields()
		{
			Latitude = null;
			Longitude = null;
			Radius = null;
			AverageRating = null;
		}

		private async Task ExeNearbyPlacesAsync()
		{
			if (IsBusy)
				return;

            if ((Latitude.HasValue) && (Longitude.HasValue) && (Radius.HasValue))
            {
				IsBusy = true;
				try
				{
					AverageRating = await _apiService.GetSurroundedAvRatingAsync(Latitude, Longitude, Radius);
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
			else
			{
				await _userDialogService.ShowUserMessage("Fehler", "Bitte alle Felder ausfüllen");
                return;
            }
        }

		private async Task ExeLogoutAsync()
		{
			if (IsBusy)
				return;

			IsBusy = true;
			try
			{
				bool confirmLogout = await _userDialogService.AskUserMessage("Logout", "Möchtest du dich abmelden?");
				if (confirmLogout)
				{
					_apiService.Logout();
					await _navigationService.NavigateToPageAsync("LoginPage");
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

