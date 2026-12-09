using System;
using Microsoft.OpenApi.Services;
using Microsoft.EntityFrameworkCore;


namespace WebAPI.Datenbank
{
	public class DbSearchResultsRepository
	{
		private readonly DbContextClass _DbAccess;

		public DbSearchResultsRepository(DbContextClass context)
		{
			_DbAccess = context;
		}

		public async Task <List<Db_SearchResults>> GetSearchResultsByUserIdAsync(Guid searchedUserId)
		{
			return await _DbAccess.SearchResults
				.Where(sr => sr.UserId == searchedUserId)
				.ToListAsync(); 
		}

		public async Task AddSearchResultAsync(Db_SearchResults searchResult)
		{
			_DbAccess.SearchResults.Add(searchResult);
			await _DbAccess.SaveChangesAsync();
		}
	}
}

