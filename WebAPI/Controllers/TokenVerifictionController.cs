using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TokenVerifictionController : ControllerBase
	{
        [Authorize]
        [HttpGet("verifyToken")]
        public IActionResult VerifyToken()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.Name)?.Value;

                if(string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { Message = "Token ist ungültig" });
                }

                return Ok(new { status = "valid", user = User.Identity?.Name});
            }
            catch
            {
                return Unauthorized(new { Message = "Token ist ungültig" });
            }
        }
	}
}

