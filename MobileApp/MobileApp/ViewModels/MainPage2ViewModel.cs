using System;
using System.Collections.ObjectModel;
using MobileApp.Services;

namespace MobileApp.ViewModels
{
    public class MainPage2ViewModel : BaseViewModel
    {
        private readonly IApiService _apiService;
        private readonly IUserDialogService _userDialogService;

        private ObservableCollection<DTOPlaces> _places = new();
        public ObservableCollection<DTOPlaces> Places
        {
            get => _places;
            set
            {
                _places = value;
                OnPropertyChanged();
            }
        }

        private double? _latitude;
        public double? Latitude
        {
            get => _latitude;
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
            get => _radius;
            set
            {
                _radius = value;
                OnPropertyChanged();
            }
        }

        public Command GetNearbyInfos { get; }

        public MainPage2ViewModel(ApiService apiService, IUserDialogService userDialogService)
        {
            _apiService = apiService;
            _userDialogService = userDialogService;

            GetNearbyInfos = new Command(async () => await ExeNearbyInfo());
        }

        public void ClearFields()
        {
            Latitude = null;
            Longitude = null;
            Radius = null;

            Places = new ObservableCollection<DTOPlaces>();
        }

        private async Task ExeNearbyInfo()
        {
            if (IsBusy)
                return;

            IsBusy = true;

            if ((Latitude.HasValue) && (Longitude.HasValue) && (Radius.HasValue))
            {
                try
                { 
                    var response = await _apiService.GetSurroundedInfoAsync(Latitude, Longitude, Radius);

                    Places.Clear();
                    foreach (var place in response)
                        Places.Add(place);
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
                await _userDialogService.ShowUserMessage("Fehlende Eingabe", "Bitte alle Felder ausfüllen");
            }
        }
    }
}

