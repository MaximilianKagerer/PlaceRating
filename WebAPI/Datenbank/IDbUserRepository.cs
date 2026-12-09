using System;
namespace WebAPI.Datenbank
{
	public interface IDbUserRepository
	{
		Task<Db_User?> GetUserByusernameAsync(string username);
		Task AddUserAsync(Db_User user);
	}
}

