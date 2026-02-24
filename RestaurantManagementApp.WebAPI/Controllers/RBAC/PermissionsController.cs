using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementApp.Application.DTOs.Permissions;
using Asp.Versioning;
using RestaurantManagementApp.Application.Services.Interfaces.Auths;

namespace RestaurantManagementApp.WebAPI.Controllers.RBAC
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/rbac/[controller]")]
    [Authorize]
    public class PermissionsController : ControllerBase
    {
        private readonly IPermissionService _permissionService;

        public PermissionsController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        /// <summary>
        /// Get all permissions
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PermissionDto>>> GetAllPermissions()
        {
            try
            {
                var permissions = await _permissionService.GetAllPermissionsAsync();
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get permission by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<PermissionDto>> GetPermissionById(Guid id)
        {
            try
            {
                var permission = await _permissionService.GetPermissionByIdAsync(id);
                if (permission == null)
                    return NotFound($"Permission with ID {id} not found");

                return Ok(permission);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Create new permission
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<PermissionDto>> CreatePermission([FromBody] CreatePermissionDto dto)
        {
            try
            {
                var permission = await _permissionService.CreatePermissionAsync(dto);
                return CreatedAtAction(nameof(GetPermissionById), new { id = permission.Id }, permission);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Update existing permission
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<PermissionDto>> UpdatePermission(Guid id, [FromBody] UpdatePermissionDto dto)
        {
            try
            {
                if (id != dto.Id)
                    return BadRequest("ID in URL does not match ID in body");

                var permission = await _permissionService.UpdatePermissionAsync(dto);
                return Ok(permission);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete permission
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePermission(Guid id)
        {
            try
            {
                var result = await _permissionService.DeletePermissionAsync(id);
                if (!result)
                    return NotFound($"Permission with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get role permissions
        /// </summary>
        [HttpGet("roles/{roleId}/permissions")]
        public async Task<ActionResult<IEnumerable<RolePermissionDto>>> GetRolePermissions(Guid roleId)
        {
            try
            {
                var rolePermissions = await _permissionService.GetRolePermissionsAsync(roleId);
                return Ok(rolePermissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Assign permissions to role
        /// </summary>
        [HttpPost("roles/assign")]
        public async Task<IActionResult> AssignPermissionsToRole([FromBody] AssignPermissionDto dto)
        {
            try
            {
                var result = await _permissionService.AssignPermissionsToRoleAsync(dto);
                if (!result)
                    return BadRequest("Failed to assign permissions to role");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Remove permission from role
        /// </summary>
        [HttpDelete("roles/{roleId}/permissions/{permissionId}")]
        public async Task<IActionResult> RemovePermissionFromRole(Guid roleId, Guid permissionId)
        {
            try
            {
                var result = await _permissionService.RemovePermissionFromRoleAsync(roleId, permissionId);
                if (!result)
                    return NotFound("Role permission assignment not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Remove all permissions from role
        /// </summary>
        [HttpDelete("roles/{roleId}/permissions")]
        public async Task<IActionResult> RemoveAllPermissionsFromRole(Guid roleId)
        {
            try
            {
                var result = await _permissionService.RemoveAllPermissionsFromRoleAsync(roleId);
                if (!result)
                    return NotFound("No permissions found for role");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get user permissions (via roles)
        /// </summary>
        [HttpGet("users/{userAccountId}/permissions")]
        public async Task<ActionResult<IEnumerable<PermissionDto>>> GetUserPermissions(Guid userAccountId)
        {
            try
            {
                var permissions = await _permissionService.GetUserPermissionsAsync(userAccountId);
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}