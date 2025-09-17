using Microsoft.AspNetCore.Mvc;
using Wirehouse2B.Services.Interfaces;

namespace Wirehouse2B.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LotController : ControllerBase
    {
        private readonly ILotService _lotService;

        public LotController(ILotService lotService)
        {
            _lotService = lotService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _lotService.GetAllAsync();
            return Ok(list);
        }

        [HttpPost("{lotId}/assign-box/{boxId}")]
        public async Task<IActionResult> AssignBox(int lotId, int boxId)
        {
            try
            {
                await _lotService.AssignBoxToLot(boxId, lotId);
                return Ok("Box assigned to Lot successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> ConfirmLots([FromQuery] List<int> lotIds)
        {
            try
            {
                if (lotIds == null || !lotIds.Any())
                    return BadRequest("No lots selected.");

                await _lotService.ConfirmLots(lotIds);
                return Ok("Selected lots confirmed successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("auto-assign/{warehouseId}")]
        public async Task<IActionResult> AutoAssign(int warehouseId)
        {
            try
            {
                await _lotService.AutoAssignBoxesToLots(warehouseId);
                return Ok("Boxes auto-assigned to Lots successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
