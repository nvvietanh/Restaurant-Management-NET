using RestaurantManagementApp.Application.DTOs.Employees;

namespace RestaurantManagementApp.Application.Services.Interfaces.Users
{
    public interface IEmployeeService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="employeeId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<string?> GetDisplayNameAsync(Guid employeeId, CancellationToken cancellationToken = default);

        // CRUD Operations
        Task<IEnumerable<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto?> GetByIdAsync(Guid id);
        Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto);
        Task<EmployeeDto> UpdateAsync(UpdateEmployeeDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
    }
}
