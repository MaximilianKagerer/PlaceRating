using System;
namespace WebAPI.Services
{
	public class JwtSettings
	{
		public string Key { get; set; } = string.Empty;
		public int ExpirationMin { get; set; } = 60; 
	}
}

