using System;
namespace WebAPI.ApiClients
{
	public interface IApiClientGooglePlaces
	{
        Task<string> GetGooglePlacesResponseAsync(double latitude, double longitude, int radius);
    }
}

