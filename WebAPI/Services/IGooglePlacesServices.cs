using System;
namespace WebAPI.Services
{
	public interface IGooglePlacesServices
	{
        Task<double?> GetSurroundedAvarageRatingsAsync(double latitude, double longitude, int radius);
        Task<List<GooglePlacesDTO>> GetSurroundedInfoAsync(double lat, double lon, int radius);
    }
}

