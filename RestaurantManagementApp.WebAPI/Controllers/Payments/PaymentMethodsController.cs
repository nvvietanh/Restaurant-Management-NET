using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementApp.Application.DTOs.Payments;
using Asp.Versioning;
using RestaurantManagementApp.Application.Services.Interfaces.Payments;

namespace RestaurantManagementApp.WebAPI.Controllers.Payments
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/payments/[controller]")]
    [Authorize] // require authenticated by default; you can refine with RBAC policies if needed
    public class PaymentMethodsController : ControllerBase
    {
        private readonly IPaymentMethodService _service;
        public PaymentMethodsController(IPaymentMethodService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentMethodDto>>> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PaymentMethodDto>> GetById(Guid id)
        {
            var pm = await _service.GetByIdAsync(id);
            return pm is null ? NotFound() : Ok(pm);
        }

        [HttpPost]
        [Authorize(Policy = "Permission:PaymentMethod.Create")] // optional policy, add if you seed it
        public async Task<ActionResult<PaymentMethodDto>> Create([FromBody] CreatePaymentMethodDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "Permission:PaymentMethod.Update")] // optional
        public async Task<ActionResult<PaymentMethodDto>> Update(Guid id, [FromBody] UpdatePaymentMethodDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");
            var updated = await _service.UpdateAsync(dto);
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "Permission:PaymentMethod.Delete")] // optional
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _service.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }
    }
}
