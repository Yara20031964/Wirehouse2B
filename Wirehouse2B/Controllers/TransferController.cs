using Microsoft.AspNetCore.Mvc;

using Wirehouse2B.Services.Interfaces;

//Note:
//لو الحاجة "مفتاحية" (Id ضروري) → غالبًا بنحطها في Route.

//لو الحاجة "فلترة" أو اختيارية → غالبًا بنحطها في Query String.
namespace Wirehouse2B.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    public class TransferController : ControllerBase
    {
        private readonly ITransferService _transferService;

        public TransferController(ITransferService transferService)
        {
            _transferService = transferService;
        }
        [HttpGet("warehouse/{warehouseId}/onhold")]
        public async Task<IActionResult> GetOnHoldByWarehouse(int warehouseId)
        {
            var transfers = await _transferService.GetOnHoldByWarehouseAsync(warehouseId);

            if (transfers == null || !transfers.Any())
                return NotFound("No OnHold transfers found for this warehouse.");
            return Ok(transfers);
        }

        [HttpGet("items")]
        public async Task<IActionResult> GetItemsByTransfers([FromQuery] List<int> ids)
        {
            if (ids == null || !ids.Any())
                return BadRequest("No transfers provided.");

            var items = await _transferService.GetItemsByTransfersAsync(ids);

            if (items == null || !items.Any())
                return NotFound("No items found for the selected transfers.");

            return Ok(items);
        }

        [HttpPost("{transferId}/verify-scan")]
        public async Task<IActionResult> VerifyScan(int transferId, [FromBody] string barcode)
        {
            var item = await _transferService.VerifyItemScanAsync(transferId, barcode);

            if (item == null)
                return NotFound($"Item with barcode {barcode} not found or already fully scanned.");

            return Ok(item);
        }
    }
}
