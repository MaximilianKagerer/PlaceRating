using System;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Datenbank
{
	public class DbUserRepository : IDbUserRepository
	{
		private readonly DbContextClass _DbAccess;

		public DbUserRepository(DbContextClass context)
		{
			_DbAccess = context;
		}

		public async Task<Db_User?> GetUserByusernameAsync(string username)
		{
			return await _DbAccess.Users.FirstOrDefaultAsync(u => u.Username == username);
		}

		public async Task AddUserAsync(Db_User user)
		{
            _DbAccess.Users.Add(user);
			await _DbAccess.SaveChangesAsync();
		}
	}
}

