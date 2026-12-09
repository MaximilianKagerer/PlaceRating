using System;
namespace WebAPI.Datenbank
{
	public interface IDbSearchResultRepository
	{
		Task<List<Db_SearchResults>> GetSearchResultsByUserID(Guid userId);
		Task AddSearchResultAsync(Db_SearchResults searchResults);
	}
}

