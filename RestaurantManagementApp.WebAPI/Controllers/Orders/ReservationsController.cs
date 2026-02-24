using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using RestaurantManagementApp.Application.Services.Interfaces.Orders;
using RestaurantManagementApp.Application.DTOs.Orders;


namespace RestaurantManagementApp.WebAPI.Controllers.Orders
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/orders/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationService _service;

        public ReservationsController(IReservationService service)
        {
            _service = service;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("holds")]
        public async Task<ActionResult> CreateHold([FromBody] CreateReservationHoldDto dto)
        {
            const string cookieName = "Restaurant_GuestId";
            string sessionId;

            // 1. Check existing cookie
            if (Request.Cookies.TryGetValue(cookieName, out var existingId))
            {
                sessionId = existingId;
            }
            else
            {
                // 2. Create new session id
                sessionId = Guid.NewGuid().ToString();

                // 3. Set cookie for client
                var cookieOptions = new CookieOptions
                {
                    Path = "/",
                    HttpOnly = true,
                    Secure = true,
                    Expires = DateTime.Now.AddDays(1)
                };
                Response.Cookies.Append(cookieName, sessionId, cookieOptions);
            }

            try
            {
                var result = await _service.TryHoldTableAsync(dto.TableId, sessionId, dto.HoldStartTime);
                if (!result.Success) return BadRequest(result.Message);
                return Ok(new { message = "Hold successful", sessionId = sessionId, hold = result.Hold });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet("holds/{id:guid}")]
        public async Task<ActionResult<ReservationHoldDto>> GetHoldById(Guid id)
        {
            try
            {
                // reuse GetById for holds if service supports; for now call GetById
                var res = await _service.GetByIdAsync(id);
                if (res == null) return NotFound();
                // map ReservationDto -> ReservationHoldDto is not implemented; return NotFound for now
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("holds/{holdId:guid}/confirm")]
        public async Task<ActionResult<ReservationDto>> ConfirmHold(Guid holdId)
        {
            try
            {
                var res = await _service.ConfirmHoldAsync(holdId);
                return Ok(res);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("holds/{holdId:guid}/release")]
        public async Task<IActionResult> ReleaseHold(Guid holdId)
        {
            try
            {
                await _service.ReleaseHoldAsync(holdId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("availability")]
        public async Task<ActionResult<bool>> CheckAvailability([FromQuery] AvailabilityQueryDto query)
        {
            try
            {
                var ok = await _service.IsAvailableAsync(query);
                return Ok(ok);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ReservationDto>> GetById(Guid id)
        {
            try
            {
                var res = await _service.GetByIdAsync(id);
                return res == null ? NotFound() : Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var result = await _service.GetPagedAsync(page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            try
            {
                await _service.CancelAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
