using Microsoft.AspNetCore.Mvc;
using Wirehouse2B.Domain.Entities;
using Wirehouse2B.NewFolder2;
using Wirehouse2B.Services.Implementations;
using Wirehouse2B.Services.Interfaces;

namespace Wirehouse2B.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PickingController : ControllerBase
    {
        private readonly IPickingService _pickingService;

        public PickingController(IPickingService pickingService, IWarehouseService warehouseService)
        {
            _pickingService = pickingService;
       
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _pickingService.GetAllAsync();
            return Ok(list);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreatePickingDto dto)
        {
            if (dto == null) return BadRequest("Picking data is required.");
            if (dto.warehouseId <= 0) return BadRequest("WarehouseId is required.");

            var picking = new Picking
            {
                warehouseId = dto.warehouseId,
                description = dto.description,
                date = dto.date ?? DateTime.Now 
            };
            try
            {
                var created = await _pickingService.CreatePickingAsync(picking);
                return Ok(created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }
        [HttpPost("{pickingId}/confirm-sorted")]
        public async Task<IActionResult> ConfirmSorted(int pickingId)
        {
            var success = await _pickingService.ConfirmSortedAsync(pickingId);

            if (!success)
                return BadRequest("Not all transfers are verified yet.");

            return Ok($"Picking {pickingId} status updated to Sorted.");
        }


    }
}
