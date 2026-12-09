using System;
namespace WebAPI.Controllers
{
	public class AuthenticationResultDTO
	{
		public bool Success { get; set; }
		public string? Token { get; set; }
		public string? ErrorMessage { get; set; }
	}
}

