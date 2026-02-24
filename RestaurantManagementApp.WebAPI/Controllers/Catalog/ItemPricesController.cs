using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementApp.Application.DTOs.Catalog;
using Asp.Versioning;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;

namespace RestaurantManagementApp.WebAPI.Controllers.Catalog
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/catalog/[controller]")]
    // [Authorize]
    public class ItemPricesController : ControllerBase
    {
        private readonly IItemPriceService _service;
        public ItemPricesController(IItemPriceService service) => _service = service;

        [HttpGet("items/{itemId:guid}/prices")]
        public async Task<ActionResult<IEnumerable<ItemPriceDto>>> GetByItem(Guid itemId)
        {
            try
            {
                var data = await _service.GetByItemAsync(itemId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("items/{itemId:guid}/prices/paged")]
        public async Task<ActionResult> GetByItemPaged(Guid itemId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _service.GetByItemPagedAsync(itemId, page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("prices/{id:guid}")]
        public async Task<ActionResult<ItemPriceDto>> GetById(Guid id)
        {
            try
            {
                var p = await _service.GetByIdAsync(id);
                return p is null ? NotFound() : Ok(p);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("items/{itemId:guid}/prices")]
        public async Task<ActionResult<ItemPriceDto>> Create(Guid itemId, CreateItemPriceDto dto)
        {
            try
            {
                // ensure itemId matches dto.ItemId (client may send itemId in URL)
                dto.ItemId = itemId;
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPut("prices/{id:guid}")]
        public async Task<ActionResult<ItemPriceDto>> Update(Guid id, UpdateItemPriceDto dto)
        {
            try
            {
                if (id != dto.Id) return BadRequest("ID mismatch");
                var updated = await _service.UpdateAsync(dto);
                return Ok(updated);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("prices/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var ok = await _service.DeleteAsync(id);
                return ok ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
