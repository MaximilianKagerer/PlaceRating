using System;
namespace WebAPI.Services
{
	public class GooglePlacesDTO
	{
		public string Name { get; set; } = String.Empty;
		public string Address { get; set; } = String.Empty;
		public string Category { get; set; } = String.Empty;
		public double? Rating { get; set; }
		public int? TotalRatings { get; set; }
	}
}

