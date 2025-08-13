using Microsoft.AspNetCore.Mvc;
using SmartParking.API.Models;
using SmartParking.API.Services;
using System.Linq;
using System.Threading.Tasks;

namespace SmartParking.API.Controllers
{
    [ApiController]
    [Route("api/parkingstructure")]
    public class ParkingStructureController : ControllerBase
    {
        private readonly ParkingStructureService _service;

        public ParkingStructureController(ParkingStructureService service)
        {
            _service = service;
        }

        private int GetOwnerId()
        {
            if (Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) &&
                int.TryParse(userIdHeader.First(), out int ownerId))
            {
                return ownerId;
            }
            return 0;
        }

        private string GetUserRole()
        {
            if (Request.Headers.TryGetValue("X-User-Role", out var roleHeader))
                return roleHeader.First();
            return "";
        }

        private IActionResult CheckOwnerAuthorization()
        {
            int ownerId = GetOwnerId();
            string role = GetUserRole();

            if (ownerId == 0)
                return Unauthorized(new { message = "User not authenticated." });

            if (role != "Owner")
                return Forbid("Access denied. Owner role required.");

            return null;
        }

        [HttpGet("mine")]
        public async Task<IActionResult> GetMyStructures()
        {
            var auth = CheckOwnerAuthorization();
            if (auth != null) return auth;

            var structures = await _service.GetStructuresByOwnerAsync(GetOwnerId());
            return Ok(structures);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddStructure([FromBody] ParkingStructure structure)
        {
            var auth = CheckOwnerAuthorization();
            if (auth != null) return auth;

            structure.Owner = null;
            // Do NOT set Spots to null, since it's non-nullable, just clear or leave as is:
           // structure.Spots.Clear();

            var created = await _service.AddStructureAsync(structure, GetOwnerId());
            return Ok(created);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStructure(int id, [FromBody] ParkingStructure structure)
        {
            var auth = CheckOwnerAuthorization();
            if (auth != null) return auth;

            structure.Id = id;
            var updated = await _service.UpdateStructureAsync(structure, GetOwnerId());

            return updated ? Ok(new { message = "Structure updated" }) : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStructure(int id)
        {
            var auth = CheckOwnerAuthorization();
            if (auth != null) return auth;

            var deleted = await _service.DeleteStructureAsync(id, GetOwnerId());
            return deleted ? Ok(new { message = "Structure deleted" }) : NotFound();
        }
    }
}
