using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementApp.Application.DTOs;
using RestaurantManagementApp.Domain.Models.Orders;
using RestaurantManagementApp.Infrastructure.Data;
using Asp.Versioning;

namespace RestaurantManagementApp.WebAPI.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public OrdersController(AppDbContext db) => _db = db;

        [HttpGet]
        [Authorize(Policy = "Permission:Order.Read")]
        public IActionResult Get()
        {
            var list = _db.Orders.Select(o => new { o.Id, Total = o.TotalAmount, o.Note }).ToList();
            return Ok(list);
        }

        [HttpPost]
        [Authorize(Policy = "Permission:Order.Create")]
        public IActionResult Create([FromBody] object dto)
        {
            // TODO: cài đặt logic thật
            return CreatedAtAction(nameof(Get), new { id = 1 }, new { message = "Order created (demo)" });
        }
    }
}
