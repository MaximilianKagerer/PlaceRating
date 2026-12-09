using System;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Services;
namespace WebAPI.Controllers
{
	[ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
		private readonly IDbAuthenticationService _authenticationService;

		public AuthenticationController(IDbAuthenticationService authenticationService)
		{
			_authenticationService = authenticationService;
		}

		[HttpPost("registerNewUser")]  
		public async Task<IActionResult> RegisterNewUser([FromBody] LoginRequestDTO request)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var result = await _authenticationService.RegisterNewUserAsync(request.Username, request.Password);
				return Ok(new {result});
			}
			catch (InvalidOperationException ex)
			{
				return Conflict(new { message = ex.Message });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { Message = ex.Message });
			}
		}

		[HttpPost("userLogin")] 
        public async Task<IActionResult> LoginUser([FromBody] LoginRequestDTO request)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			try
			{
				var result = await _authenticationService.LoginUserAsync(request);

				if (!result.Success)
				{
					return Unauthorized(new { message = result.ErrorMessage });
				}

				return Ok(new { token = result.Token });

			}
			catch (Exception ex)
			{
				return StatusCode(500, new { Message = ex.Message });
			}
		}
	}
}

