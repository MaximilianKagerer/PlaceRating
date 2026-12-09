using System;
using WebAPI.Controllers;

namespace WebAPI.Services
{
	public interface IDbAuthenticationService
	{
		Task<string> RegisterNewUserAsync(string username, string password);
		Task<AuthenticationResultDTO> LoginUserAsync(LoginRequestDTO loginRequest);
	}
}

