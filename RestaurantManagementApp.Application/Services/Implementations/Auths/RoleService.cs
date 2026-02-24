using RestaurantManagementApp.Application.DTOs.Roles;
using RestaurantManagementApp.Application.DTOs.Permissions;
using RestaurantManagementApp.Application.Services.Interfaces.Auths;
using RestaurantManagementApp.Domain.Models.Users.Rbac;
using RestaurantManagementApp.Domain.Models.Users.Authentication;
using RestaurantManagementApp.Domain.Models.Users.Employees;
using RestaurantManagementApp.Domain.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Application.Services.Implementations.Auths
{
    public class RoleService : IRoleService
    {
        private readonly IRepository<Role> _roleRepo;
        private readonly IRepository<Permission> _permissionRepo;
        private readonly IRepository<RolePermission> _rolePermissionRepo;
        private readonly IRepository<UserRole> _userRoleRepo;
        private readonly IRepository<Employee> _employeeRepo;
        private readonly IRepository<UserAccount> _userAccountRepo;
        private readonly IUnitOfWork _uow;

        public RoleService(
            IRepository<Role> roleRepo,
            IRepository<Permission> permissionRepo,
            IRepository<RolePermission> rolePermissionRepo,
            IRepository<UserRole> userRoleRepo,
            IRepository<Employee> employeeRepo,
            IRepository<UserAccount> userAccountRepo,
            IUnitOfWork uow)
        {
            _roleRepo = roleRepo;
            _permissionRepo = permissionRepo;
            _rolePermissionRepo = rolePermissionRepo;
            _userRoleRepo = userRoleRepo;
            _employeeRepo = employeeRepo;
            _userAccountRepo = userAccountRepo;
            _uow = uow;
        }

        public async Task<RoleDto> CreateRoleAsync(CreateRoleDto dto)
        {
            var role = new Role
            {
                RoleName = dto.Name,
                Description = dto.Description,
                IsAdmin = false,
                IsImmutable = false,
                CreatedDate = DateTime.UtcNow
            };

            await _roleRepo.AddAsync(role);

            if (dto.PermissionIds?.Any() == true)
            {
                foreach (var pid in dto.PermissionIds)
                {
                    await _rolePermissionRepo.AddAsync(new RolePermission { RoleId = role.Id, PermissionId = pid });
                }
            }

            await _uow.SaveChangesAsync();

            return new RoleDto
            {
                Id = role.Id,
                Name = role.RoleName,
                Description = role.Description,
                IsActive = !role.IsDeleted,
                CreatedAt = role.CreatedDate,
                UpdatedAt = role.ModifiedDate ?? role.CreatedDate,
                Permissions = new List<PermissionDto>()
            };
        }

        public async Task<bool> DeleteRoleAsync(Guid Id)
        {
            var role = await _roleRepo.GetByIdAsync(Id);
            if (role == null) return false;
            await _roleRepo.DeleteAsync(role);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
        {
            var roles = await _roleRepo.GetAllAsync();
            return roles.Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.RoleName,
                Description = r.Description,
                IsActive = !r.IsDeleted,
                CreatedAt = r.CreatedDate,
                UpdatedAt = r.ModifiedDate ?? r.CreatedDate,
                Permissions = new List<PermissionDto>()
            });
        }

        public async Task<RoleDto?> GetRoleByIdAsync(Guid Id)
        {
            var role = await _roleRepo.GetByIdAsync(Id);
            if (role == null) return null;

            // load permissions via rolePermission repo
            var rps = await _rolePermissionRepo.FindAsync(rp => rp.RoleId == role.Id);
            var perms = new List<PermissionDto>();
            foreach (var rp in rps)
            {
                var p = await _permissionRepo.GetByIdAsync(rp.PermissionId);
                if (p != null)
                {
                    perms.Add(new PermissionDto
                    {
                        Id = p.Id,
                        Name = p.Resource + "." + p.Action,
                        Description = p.Description,
                        IsActive = !p.IsDeleted,
                        CreatedDate = p.CreatedDate,
                        ModifiedDate = p.ModifiedDate ?? p.CreatedDate,
                        CreatedBy = p.CreatedBy,
                        ModifiedBy = p.ModifiedBy
                    });
                }
            }

            return new RoleDto
            {
                Id = role.Id,
                Name = role.RoleName,
                Description = role.Description,
                IsActive = !role.IsDeleted,
                CreatedAt = role.CreatedDate,
                UpdatedAt = role.ModifiedDate ?? role.CreatedDate,
                Permissions = perms
            };
        }

        public async Task<IEnumerable<RoleDto>> GetEmployeeRolesAsync(Guid employeeId)
        {
            var emp = await _employeeRepo.GetByIdAsync(employeeId);
            if (emp == null) return Enumerable.Empty<RoleDto>();

            if (emp.UserAccountId.HasValue && emp.UserAccountId.Value != Guid.Empty)
            {
                return await GetUserRolesAsync(emp.UserAccountId.Value);
            }

            return Enumerable.Empty<RoleDto>();
        }

        public async Task<IEnumerable<RoleDto>> GetUserRolesAsync(Guid userAccountId)
        {
            var urs = await _userRoleRepo.FindAsync(ur => ur.UserAccountId == userAccountId);
            var roles = new List<RoleDto>();
            foreach (var ur in urs)
            {
                var r = await _roleRepo.GetByIdAsync(ur.RoleId);
                if (r != null)
                {
                    roles.Add(new RoleDto
                    {
                        Id = r.Id,
                        Name = r.RoleName,
                        Description = r.Description,
                        IsActive = !r.IsDeleted,
                        CreatedAt = r.CreatedDate,
                        UpdatedAt = r.ModifiedDate ?? r.CreatedDate,
                        Permissions = new List<PermissionDto>()
                    });
                }
            }
            return roles;
        }

        public async Task<bool> AssignPermissionToRoleAsync(Guid roleId, Guid permissionId)
        {
            var exists = await _rolePermissionRepo.AnyAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);
            if (exists) return false;
            await _rolePermissionRepo.AddAsync(new RolePermission { RoleId = roleId, PermissionId = permissionId });
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemovePermissionFromRoleAsync(Guid roleId, Guid permissionId)
        {
            var rps = await _rolePermissionRepo.FindAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);
            var found = rps.ToList();
            if (!found.Any()) return false;
            foreach (var f in found) await _rolePermissionRepo.DeleteAsync(f);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignRoleToEmployeeAsync(Guid employeeId, Guid roleId)
        {
            var emp = await _employeeRepo.GetByIdAsync(employeeId);
            if (emp == null) return false;
            var userId = emp.UserAccountId;
            if (!userId.HasValue || userId.Value == Guid.Empty) return false;
            return await AssignRoleToUserAsync(userId.Value, roleId);
        }

        private async Task<bool> AssignRoleToUserAsync(Guid userAccountId, Guid roleId)
        {
            var exists = await _userRoleRepo.AnyAsync(ur => ur.UserAccountId == userAccountId && ur.RoleId == roleId);
            if (exists) return false;
            await _userRoleRepo.AddAsync(new UserRole { UserAccountId = userAccountId, RoleId = roleId, AssignedAt = DateTime.UtcNow, AssignedBy = "system" });
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveRoleFromEmployeeAsync(Guid employeeId, Guid roleId)
        {
            var emp = await _employeeRepo.GetByIdAsync(employeeId);
            if (emp == null) return false;
            var userId = emp.UserAccountId;
            if (!userId.HasValue || userId.Value == Guid.Empty) return false;
            var urs = await _userRoleRepo.FindAsync(ur => ur.UserAccountId == userId.Value && ur.RoleId == roleId);
            var found = urs.ToList();
            if (!found.Any()) return false;
            foreach (var f in found) await _userRoleRepo.DeleteAsync(f);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<RoleDto> UpdateRoleAsync(Guid Id, UpdateRoleDto dto)
        {
            var role = await _roleRepo.GetByIdAsync(Id);
            if (role == null) throw new InvalidOperationException("Role not found");
            role.RoleName = dto.Name;
            role.Description = dto.Description;
            role.ModifiedDate = DateTime.UtcNow;
            role.IsImmutable = false;
            // update permissions: sync
            var existingRps = (await _rolePermissionRepo.FindAsync(rp => rp.RoleId == role.Id)).ToList();
            var toKeep = dto.PermissionIds ?? new List<Guid>();
            // remove not in toKeep
            foreach (var rp in existingRps)
            {
                if (!toKeep.Contains(rp.PermissionId))
                {
                    await _rolePermissionRepo.DeleteAsync(rp);
                }
            }
            // add missing
            foreach (var pid in toKeep)
            {
                if (!existingRps.Any(rp => rp.PermissionId == pid))
                {
                    await _rolePermissionRepo.AddAsync(new RolePermission { RoleId = role.Id, PermissionId = pid });
                }
            }

            await _roleRepo.UpdateAsync(role);
            await _uow.SaveChangesAsync();

            // return updated
            return await GetRoleByIdAsync(role.Id) ?? throw new InvalidOperationException("Failed to return updated role");
        }

        public async Task<IEnumerable<PermissionDto>> GetRolePermissionsAsync(Guid roleId)
        {
            var rps = await _rolePermissionRepo.FindAsync(rp => rp.RoleId == roleId);
            var perms = new List<PermissionDto>();
            foreach (var rp in rps)
            {
                var p = await _permissionRepo.GetByIdAsync(rp.PermissionId);
                if (p == null) continue;
                perms.Add(new PermissionDto
                {
                    Id = p.Id,
                    Name = p.Resource + "." + p.Action,
                    Description = p.Description,
                    Module = p.Resource,
                    Action = p.Action,
                    IsActive = !p.IsDeleted,
                    CreatedDate = p.CreatedDate,
                    ModifiedDate = p.ModifiedDate ?? p.CreatedDate,
                    CreatedBy = p.CreatedBy,
                    ModifiedBy = p.ModifiedBy
                });
            }
            return perms;
        }
    }
}
