using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using WebAPI.Services;


namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GooglePlacesController : ControllerBase
    {
        private readonly IGooglePlacesServices _googlePlacesService;

        public GooglePlacesController(IGooglePlacesServices googlePlacesService)
        {
            _googlePlacesService = googlePlacesService;
        }

        [Authorize]
        [HttpGet("length-nearby-search")]
        public async Task<IActionResult> GetNearbyPlaces_Length(
            [FromQuery, Required] double latitude,
            [FromQuery, Required] double longitude,
            [FromQuery, Required] int radius)
        {
            try
            {
                var avarageRating = await _googlePlacesService.GetSurroundedAvarageRatingsAsync(latitude, longitude, radius);

                if (avarageRating.HasValue)
                {
                    return Ok(avarageRating.Value);
                }
                else
                {
                    return NotFound("An diesen Koordinaten keine Restaurants mit Bewertung gefunden");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Fehler beim Google Server: {ex.Message}");
            }
        }

        [Authorize]
        [HttpGet("nearby-info")]
        public async Task<IActionResult> GetNearbyInfo(
            [FromQuery, Required] double latitude,
            [FromQuery, Required] double longitude,
            [FromQuery, Required] int radius)
        {
            try
            {
                var SurroundedInfos = await _googlePlacesService.GetSurroundedInfoAsync(latitude, longitude, radius);

                if (SurroundedInfos != null && SurroundedInfos.Any())
                {
                    return Ok(SurroundedInfos);
                }
                else
                {
                    return NotFound("Keine Infos zu den gegebenen Koordinaten");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Fehler beim Google Server: {ex.Message}");
            }
        }
    }
}

