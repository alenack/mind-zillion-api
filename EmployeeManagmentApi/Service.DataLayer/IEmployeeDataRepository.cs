using EmployeeManagementApi.Models;

namespace EmployeeManagementApi.Service.DataLayer;

public interface IEmployeeDataRepository
{
    Task<List<EmployeeDto>> GetEmployeesAsync();
    Task<EmployeeDto?> SaveEmployeeAsync(EmployeeSaveRequest request, int? routeId);
    Task<bool> DeleteEmployeeAsync(int id);
}
