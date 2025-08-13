using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartParking.API.Models;
using SmartParking.API.Services;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SmartParking.API.Controllers
{
    [ApiController]
    [Route("api/parkingspot")]
    [Authorize]
    public class ParkingSpotController : ControllerBase
    {
        private readonly OwnerService _service;

        public ParkingSpotController(OwnerService service)
        {
            _service = service;
        }

        private int GetOwnerId()
        {
            string ownerIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(ownerIdStr, out int ownerId) ? ownerId : 0;
        }

        [HttpGet("bystructure/{structureId}")]
        public async Task<IActionResult> GetSpots(int structureId)
        {
            var spots = await _service.GetSpotsByStructureAsync(structureId);
            return Ok(spots);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddSpot([FromBody] ParkingSpot spot)
        {
            int ownerId = GetOwnerId();
            if (ownerId == 0) return Unauthorized();

            var newSpot = await _service.AddSpotAsync(spot);
            return Ok(new { message = "Spot added", spot = newSpot });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSpot(int id, [FromBody] ParkingSpot updatedSpot)
        {
            int ownerId = GetOwnerId();
            if (ownerId == 0) return Unauthorized();

            updatedSpot.Id = id;
            var updated = await _service.UpdateSpotAsync(updatedSpot, ownerId);
            if (!updated) return NotFound();

            return Ok(new { message = "Spot updated" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSpot(int id)
        {
            int ownerId = GetOwnerId();
            if (ownerId == 0) return Unauthorized();

            var deleted = await _service.DeleteSpotAsync(id, ownerId);
            if (!deleted) return NotFound();

            return Ok(new { message = "Spot deleted" });
        }
    }
}
