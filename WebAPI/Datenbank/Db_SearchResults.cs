using System;
using WebAPI.Datenbank;

namespace WebAPI.Datenbank
{
	public class Db_SearchResults
	{
		public Guid SearchId { get; set; }
		public Guid UserId { get; set; }
		public double Lat { get; set; }
		public double Lon { get; set; }
		public int Radius { get; set; }
		public double AvRating { get; set; }

		public Db_User? User { get; set; }
    }
	
}

