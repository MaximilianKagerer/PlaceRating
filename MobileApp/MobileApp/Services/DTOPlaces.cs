using System;
namespace MobileApp.Services
{
    public class DTOPlaces
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Category { get; set; }
        public double? Rating { get; set; }
        public int? TotalRatings { get; set; }
    }
}

