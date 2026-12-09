using System;
using WebAPI.Datenbank;
using BCrypt.Net;
using WebAPI.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.Options;
using WebAPI.Controllers;

namespace WebAPI.Services
{
	public class DbAuthenticationService : IDbAuthenticationService
    {
		private readonly IDbUserRepository _DbUserRepository;
		private readonly JwtSettings _jwtSettings;

		public DbAuthenticationService(IDbUserRepository userRepository, IOptions<JwtSettings> jwtOptions)
		{
			_DbUserRepository = userRepository;
			_jwtSettings = jwtOptions.Value;
		}

		public async Task<string> RegisterNewUserAsync(string username, string password)
		{
			var existingUser = await _DbUserRepository.GetUserByusernameAsync(username);
			if (existingUser != null)
				throw new InvalidOperationException("Benutzername existiert bereits");

			var hashedPW = BCrypt.Net.BCrypt.HashPassword(password);
			var newUser = new Db_User
			{
				UserID = Guid.NewGuid(),
				Username = username,
				HashedPw = hashedPW
			};
			await _DbUserRepository.AddUserAsync(newUser);
			return "Benutzer erfolgreich registriert";
		}

		public async Task<AuthenticationResultDTO> LoginUserAsync(LoginRequestDTO loginRequest)
		{
			var user = await _DbUserRepository.GetUserByusernameAsync(loginRequest.Username);

			if (user == null)
			{
				return new AuthenticationResultDTO
				{
					Success = false,
					ErrorMessage = "Dieser Benutzer existiert nicht."
				};
			}

			var validPW = BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.HashedPw);

			if (!validPW)
			{
				return new AuthenticationResultDTO
				{
					Success = false,
					ErrorMessage = "Das Passwort ist ungültig."
				};
			}

			var tokenHandler = new JwtSecurityTokenHandler();
			var key = Encoding.ASCII.GetBytes(_jwtSettings.Key);
			var tokenDescriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(new[]
				{
					new Claim(ClaimTypes.Name, user.UserID.ToString())
				}),
				Expires = DateTime.UtcNow.AddHours(1),
				SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
			};

			var token = tokenHandler.CreateToken(tokenDescriptor);

			return new AuthenticationResultDTO
			{
				Success = true,
				Token = tokenHandler.WriteToken(token)
			};
		}
    }
}

