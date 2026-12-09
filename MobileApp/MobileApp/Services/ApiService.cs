using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;

namespace MobileApp.Services;

public class ApiService : IApiService
{
	private readonly HttpClient _httpClient;

	public ApiService(HttpClient client)
	{
        _httpClient = client ?? throw new ArgumentNullException(nameof(client));

        Console.WriteLine($"HttpClient BaseAdress in ApiService Konstruktor: {_httpClient.BaseAddress}");
	}

	public async Task<bool> RegisterNewUserAsync(string username, string password)
    {
        var dto = new
        { Username = username,
          Password = password };
        var serializedParameter = new StringContent(
            JsonSerializer.Serialize(dto),
            Encoding.UTF8,
            "application/json"
        );

        try
        {
            Console.WriteLine($"Request URL: {_httpClient.BaseAddress}api/Authentication/registerNewUser");
            Console.WriteLine($"Request Body: {JsonSerializer.Serialize(dto)}");

            var response = await _httpClient.PostAsync("api/Authentication/registerNewUser", serializedParameter);

            Console.WriteLine($"Response Status: {response.StatusCode}");
            Console.WriteLine($"Response Content: {await response.Content.ReadAsStringAsync()}");

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
            throw;
        }
    }


    public async Task<bool> LoginUserAsync(string username, string password)
    {
        var dto = new 
        { Username= username,
          Password = password
        };
        var serializedParameter = new StringContent(
            JsonSerializer.Serialize(dto),
            Encoding.UTF8,
            "application/json"
        );

        try
        {
            Console.WriteLine($"Request URL: {_httpClient.BaseAddress}api/Authentication/userLogin");
            Console.WriteLine($"Request Body: {JsonSerializer.Serialize(dto)}");

            var response = await _httpClient.PostAsync("api/Authentication/userLogin", serializedParameter);

            Console.WriteLine($"Response Status: {response.StatusCode}");
            var responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Response Content: {responseContent}");

            if (response.IsSuccessStatusCode)
            {
                using var doc = JsonDocument.Parse(responseContent);
                var token = doc.RootElement.GetProperty("token").GetString();

                Preferences.Set("jwt_token", token);

                Console.WriteLine($"Token bei Anmeldung: {token}");

                return true;
            }
            else
            {
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
            throw;
        }
    }

    public async Task<double?> GetSurroundedAvRatingAsync(double? lat, double? lon, int? radius)
    { 
        var token = Preferences.Get("jwt_token", string.Empty);

        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        Console.WriteLine($"Authorization-Header: {_httpClient.DefaultRequestHeaders.Authorization}");

        var url = $"/api/GooglePlaces/length-nearby-search?latitude={lat}&longitude={lon}&radius={radius}";
		var response = await _httpClient.GetAsync(url);

		if(response.IsSuccessStatusCode)
		{
			var backEndResponse = await response.Content.ReadAsStringAsync();
			return double.Parse(backEndResponse);
		}
		else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
		{
			return null;
		}
		else
		{
			throw new Exception($"Fehler beim Abfragen der GoogleApiFunktion: {response.ReasonPhrase}");
		}
	}

    public async Task<List<DTOPlaces>> GetSurroundedInfoAsync(double? lat, double? lon, int? radius)
    {
        var token = Preferences.Get("jwt_token", string.Empty);

        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var url = $"/api/GooglePlaces/nearby-info?latitude={lat}&longitude={lon}&radius={radius}";
        var response = await _httpClient.GetAsync(url);

        if(response.IsSuccessStatusCode)
        {
            var backEndResponse = await response.Content.ReadAsStringAsync();
            var places = JsonSerializer.Deserialize<List<DTOPlaces>>(backEndResponse, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return places ?? new List<DTOPlaces>();
        }
        else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return new List<DTOPlaces>();
        }
        else
        {
            throw new Exception($"Fehler beim Abfragen der GoogleApiFunktion: {response.ReasonPhrase}");
        }
    }

	public async Task AddAuthorizationHeaderAsync()
	{
		var token = await SecureStorage.Default.GetAsync("JwtToken");
		if (!string.IsNullOrEmpty(token))
		{
			_httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
		}
	}

    public void Logout()
    {
        Preferences.Remove("jwt_token");
    }
}

