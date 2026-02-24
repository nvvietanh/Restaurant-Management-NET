using RestaurantManagementApp.Application.DTOs.Permissions;
using RestaurantManagementApp.Application.Services.Interfaces.Auths;
using RestaurantManagementApp.Domain.Models.Users.Rbac;
using RestaurantManagementApp.Domain.Repositories.Interfaces;
using RestaurantManagementApp.Domain.Models.Users.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Application.Services.Implementations.Auths
{
    public class PermissionService : IPermissionService
    {
        private readonly IRepository<Permission> _permissionRepo;
        private readonly IRepository<RolePermission> _rolePermissionRepo;
        private readonly IRepository<Role> _roleRepo;
        private readonly IRepository<UserRole> _userRoleRepo;
        private readonly IUnitOfWork _uow;

        public PermissionService(
            IRepository<Permission> permissionRepo,
            IRepository<RolePermission> rolePermissionRepo,
            IRepository<Role> roleRepo,
            IRepository<UserRole> userRoleRepo,
            IUnitOfWork uow)
        {
            _permissionRepo = permissionRepo;
            _rolePermissionRepo = rolePermissionRepo;
            _roleRepo = roleRepo;
            _userRoleRepo = userRoleRepo;
            _uow = uow;
        }

        public async Task<PermissionDto> CreatePermissionAsync(CreatePermissionDto dto)
        {
            var p = new Permission
            {
                Resource = dto.Module ?? string.Empty,
                Action = dto.Action ?? string.Empty,
                Description = dto.Description,
                CreatedDate = DateTime.UtcNow
            };
            await _permissionRepo.AddAsync(p);
            await _uow.SaveChangesAsync();
            return new PermissionDto
            {
                Id = p.Id,
                Name = p.Resource + "." + p.Action,
                Description = p.Description,
                IsActive = !p.IsDeleted,
                CreatedDate = p.CreatedDate,
                ModifiedDate = p.ModifiedDate ?? p.CreatedDate
            };
        }

        public async Task<bool> DeletePermissionAsync(Guid Id)
        {
            var p = await _permissionRepo.GetByIdAsync(Id);
            if (p == null) return false;
            await _permissionRepo.DeleteAsync(p);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<PermissionDto>> GetAllPermissionsAsync()
        {
            var perms = await _permissionRepo.GetAllAsync();
            return perms.Select(p => new PermissionDto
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

        public async Task<PermissionDto?> GetPermissionByIdAsync(Guid Id)
        {
            var p = await _permissionRepo.GetByIdAsync(Id);
            if (p == null) return null;
            return new PermissionDto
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
            };
        }

        public async Task<IEnumerable<RolePermissionDto>> GetRolePermissionsAsync(Guid roleId)
        {
            var rps = await _rolePermissionRepo.FindAsync(rp => rp.RoleId == roleId);
            var result = new List<RolePermissionDto>();
            foreach (var rp in rps)
            {
                var p = await _permissionRepo.GetByIdAsync(rp.PermissionId);
                var role = await _roleRepo.GetByIdAsync(rp.RoleId);
                if (p != null && role != null)
                {
                    result.Add(new RolePermissionDto
                    {
                        RoleId = role.Id,
                        PermissionId = p.Id,
                        RoleName = role.RoleName,
                        PermissionName = p.Resource + "." + p.Action,
                        PermissionDescription = p.Description,
                        Module = p.Resource,
                        Action = p.Action,
                        AssignedDate = rp is { } ? rp.GetType().GetProperty("CreatedDate")?.GetValue(rp) as DateTime? ?? DateTime.UtcNow : DateTime.UtcNow
                    });
                }
            }
            return result;
        }

        public async Task<bool> AssignPermissionsToRoleAsync(AssignPermissionDto dto)
        {
            foreach (var pid in dto.PermissionIds)
            {
                var exists = await _rolePermissionRepo.AnyAsync(rp => rp.RoleId == dto.RoleId && rp.PermissionId == pid);
                if (!exists)
                {
                    await _rolePermissionRepo.AddAsync(new RolePermission { RoleId = dto.RoleId, PermissionId = pid });
                }
            }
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

        public async Task<bool> RemoveAllPermissionsFromRoleAsync(Guid roleId)
        {
            var rps = await _rolePermissionRepo.FindAsync(rp => rp.RoleId == roleId);
            var list = rps.ToList();
            foreach (var f in list) await _rolePermissionRepo.DeleteAsync(f);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<PermissionDto>> GetUserPermissionsAsync(Guid userAccountId)
        {
            // fetch user roles and aggregate permissions
            var userRoles = await _userRoleRepo.FindAsync(ur => ur.UserAccountId == userAccountId);
            var perms = new List<PermissionDto>();
            foreach (var ur in userRoles)
            {
                var rps = await _rolePermissionRepo.FindAsync(rp => rp.RoleId == ur.RoleId);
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
                            Module = p.Resource,
                            Action = p.Action,
                            IsActive = !p.IsDeleted,
                            CreatedDate = p.CreatedDate,
                            ModifiedDate = p.ModifiedDate ?? p.CreatedDate,
                            CreatedBy = p.CreatedBy,
                            ModifiedBy = p.ModifiedBy
                        });
                    }
                }
            }
            return perms.DistinctBy(p => p.Id);
        }

        public async Task<PermissionDto> UpdatePermissionAsync(UpdatePermissionDto dto)
        {
            var p = await _permissionRepo.GetByIdAsync(dto.Id);
            if (p == null) throw new InvalidOperationException("Permission not found");
            p.Resource = dto.Module;
            p.Action = dto.Action;
            p.Description = dto.Description;
            p.ModifiedDate = DateTime.UtcNow;
            await _permissionRepo.UpdateAsync(p);
            await _uow.SaveChangesAsync();
            return new PermissionDto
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
            };
        }
    }
}
