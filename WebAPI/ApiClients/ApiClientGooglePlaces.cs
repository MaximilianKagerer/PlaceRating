using System.Globalization;
using Microsoft.Extensions.Options;
using WebAPI.Properties;


namespace WebAPI.ApiClients
{
	public class ApiClientGooglePlaces : IApiClientGooglePlaces
    {
		private readonly HttpClient _httpClient;
		private readonly GooglePlacesOptions _options;

		public ApiClientGooglePlaces(HttpClient httpClient, IOptions<GooglePlacesOptions> options)
		{
			_httpClient = httpClient;
			_options = options.Value;
        }

		public async Task<string> GetGooglePlacesResponseAsync(double lat, double lon, int radius)
		{
			string url = $"https://maps.googleapis.com/maps/api/place/nearbysearch/json?" +
						 $"location={lat.ToString(CultureInfo.InvariantCulture)},{lon.ToString(CultureInfo.InvariantCulture)}&radius={radius}&key={_options.ApiKey}";

			var response = await _httpClient.GetAsync(url);

			if (!response.IsSuccessStatusCode)
			{
				var content = await response.Content.ReadAsStringAsync();
				throw new HttpRequestException($"Fehler bei der Google Places API: {response.StatusCode} - {response.ReasonPhrase}\n{content}");
			}
			return await response.Content.ReadAsStringAsync();
		}
	}
}


