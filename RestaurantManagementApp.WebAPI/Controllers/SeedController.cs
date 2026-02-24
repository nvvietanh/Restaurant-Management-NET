// using Microsoft.AspNetCore.Mvc;
// using RestaurantManagementApp.Infrastructure.Services;
// using Asp.Versioning;

// namespace RestaurantManagementApp.WebAPI.Controllers
// {
//     [ApiController]
//     [ApiVersion("1.0")]
//     [Route("api/v{version:apiVersion}/[controller]")]
//     public class SeedController : ControllerBase
//     {
//         private readonly SeedService _seedService;

//         public SeedController(SeedService seedService)
//         {
//             _seedService = seedService;
//         }

//         /// <summary>
//         /// Seed default permissions and roles
//         /// </summary>
//         [HttpPost("permissions-roles")]
//         public async Task<IActionResult> SeedPermissionsAndRoles()
//         {
//             try
//             {
//                 await _seedService.SeedDefaultPermissionsAndRolesAsync();
//                 return Ok(new { message = "Default permissions and roles seeded successfully" });
//             }
//             catch (Exception ex)
//             {
//                 return StatusCode(500, $"Error seeding permissions and roles: {ex.Message}");
//             }
//         }

//         /// <summary>
//         /// Assign Administrator role to a user by email
//         /// </summary>
//         [HttpPost("assign-admin/{email}")]
//         public async Task<IActionResult> AssignAdminRole(string email)
//         {
//             try
//             {
//                 await _seedService.AssignPermissionsToUserAsync(email);
//                 return Ok(new { message = $"Administrator role assigned to {email} successfully" });
//             }
//             catch (ArgumentException ex)
//             {
//                 return NotFound(ex.Message);
//             }
//             catch (Exception ex)
//             {
//                 return StatusCode(500, $"Error assigning admin role: {ex.Message}");
//             }
//         }

//         /// <summary>
//         /// Complete seeding - permissions, roles, and assign admin to demo@example.com
//         /// </summary>
//         [HttpPost("complete")]
//         public async Task<IActionResult> CompleteSeed()
//         {
//             try
//             {
//                 // First seed permissions and roles
//                 await _seedService.SeedDefaultPermissionsAndRolesAsync();
                
//                 // Then assign admin role to demo user
//                 await _seedService.AssignPermissionsToUserAsync("demo@example.com");

//                 return Ok(new { 
//                     message = "Complete seeding finished successfully",
//                     details = new
//                     {
//                         permissionsAndRoles = "Seeded",
//                         demoUserRole = "Administrator role assigned to demo@example.com"
//                     }
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return StatusCode(500, $"Error in complete seeding: {ex.Message}");
//             }
//         }
//     }
// }