using System;
namespace MobileApp.Services
{
	public interface IApiService
	{
        Task<bool> RegisterNewUserAsync(string username, string password);
        Task<bool> LoginUserAsync(string username, string password);
        Task<double?> GetSurroundedAvRatingAsync(double? lat, double? lon, int? radius);
        Task<List<DTOPlaces>> GetSurroundedInfoAsync(double? lat, double? lon, int? radius);
        Task AddAuthorizationHeaderAsync();
        void Logout();
    }
}

