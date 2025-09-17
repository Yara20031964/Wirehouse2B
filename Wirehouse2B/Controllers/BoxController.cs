using Microsoft.AspNetCore.Mvc;
using Wirehouse2B.Services.Implementations;
using Wirehouse2B.Services.Interfaces;

namespace Wirehouse2B.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BoxController : ControllerBase
    {
        private readonly IBoxService _service;
        public BoxController(IBoxService service) => _service = service;


        [HttpGet("warehouse/{warehouseId}/ready-for-boxing")]
        public async Task<IActionResult> GetReadyForBoxing(int warehouseId)
        {
            var transfers = await _service.GetReadyForBoxing(warehouseId);
            if (transfers == null || !transfers.Any())
                return NotFound("No transfers ready for boxing.");
            return Ok(transfers);
        }

        [HttpPost("{transferId}/create-box")]
        public async Task<IActionResult> CreateBox(int transferId)
        {
            try
            {
                var box = await _service.CreateBoxAsync(transferId);
                return Ok(box);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{boxId}/assign-items")]
        public async Task<IActionResult> AssignItems(int boxId, [FromBody] List<int> itemIds)
        {
            try
            {
                await _service.AssignItemsToBox(boxId, itemIds);
                return Ok("Items assigned successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("{transferId}/confirm-boxed")]
        public async Task<IActionResult> ConfirmBoxed(int transferId)
        {
            try
            {
                await _service.ConfirmBoxed(transferId);
                return Ok("Transfer confirmed as Boxed.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
