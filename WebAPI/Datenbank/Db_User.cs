using System;
using WebAPI.Datenbank;

namespace WebAPI.Datenbank
{
	public class Db_User
	{
		public Guid UserID { get; set; }
		public string Username { get; set; } = string.Empty;
		public string HashedPw { get; set; } = string.Empty;

		public ICollection<Db_SearchResults> SearchResults { get; set; } = new List<Db_SearchResults>();
    }
		
}

