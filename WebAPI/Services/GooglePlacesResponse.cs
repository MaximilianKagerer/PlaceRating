using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace WebAPI.Services
{
	public class GooglePlacesResponse
	{
		[JsonPropertyName("results")]
		public List<GooglePlace>? Results { get; set; }
	}
}

