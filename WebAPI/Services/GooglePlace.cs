using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace WebAPI.Services
{
	public class GooglePlace
	{
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("vicinity")]
        public string? Vicinity { get; set; }

        [JsonPropertyName("types")]
        public List<string>? Types { get; set; }

        [JsonPropertyName("rating")]
        public double? Rating { get; set; }

        [JsonPropertyName("user_ratings_total")]
        public int? UserRatingsTotal { get; set; }
    }
}

