using System.Text.Json;
using WebAPI.ApiClients;
using Newtonsoft.Json.Linq;

namespace WebAPI.Services
{
	public class GooglePlacesServices : IGooglePlacesServices
	{
        private readonly IApiClientGooglePlaces _ApiClientGooglePlaces;

		public GooglePlacesServices(IApiClientGooglePlaces ApiClientGooglePlaces)
		{
            _ApiClientGooglePlaces = ApiClientGooglePlaces;
		}

		public async Task<double?> GetSurroundedAvarageRatingsAsync(double lat, double lon, int radius)
		{
			try
			{
				var apiClientresults = await _ApiClientGooglePlaces.GetGooglePlacesResponseAsync(lat, lon, radius);

				var parsedJson = JObject.Parse(apiClientresults);
				var parsedresults = parsedJson["results"];

				double sumRatings = 0;
				double totalRestaurants = 0;

				if (parsedresults == null)
					return null;

                foreach (var res in parsedresults)
                {
                    if (res["rating"] is JToken ratingToken &&
                        (ratingToken.Type == JTokenType.Float || ratingToken.Type == JTokenType.Integer))
                    {
                        double rating = ratingToken.Value<double>();
                        sumRatings += rating;
                        totalRestaurants++;
                    }
                }

                if (totalRestaurants > 0)
				{
					return sumRatings / totalRestaurants;
				}
				else
				{
					return null;
				}
			}
			catch (JsonException)
			{
				throw new ApplicationException("Fehler beim Parsen. Antwort der API ungültig");
			}
		}

		public async Task<List<GooglePlacesDTO>> GetSurroundedInfoAsync(double lat, double lon, int radius)
		{
			try
			{
				var apiClientresponse = await _ApiClientGooglePlaces.GetGooglePlacesResponseAsync(lat, lon, radius);

				var parsed = JsonSerializer.Deserialize<GooglePlacesResponse>(apiClientresponse, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});

				if (parsed?.Results == null || parsed.Results.Count == 0)
					return new List<GooglePlacesDTO>();

				var result = parsed.Results.Select(p => new GooglePlacesDTO
				{
					Name = p.Name ?? "Unbekannter Name",
					Address = p.Vicinity ?? "Unbekannte Adresse",
					Category = p.Types?.FirstOrDefault() ?? "Unbekannte Kategorie",
					Rating = p.Rating ?? 0, 
					TotalRatings = p.UserRatingsTotal ?? 0
				}).ToList();

				return result;
			}
            catch (JsonException)
            {
                throw new ApplicationException("Fehler beim Parsen. Antwort der API ungültig");
            }
        }
    }
}

