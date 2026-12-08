using EmployeeManagementApi.Models;

namespace EmployeeManagementApi.Service.BusinessLayer;

public interface IEmployeeBusinessService
{
    Task<List<EmployeeDto>> GetEmployeesAsync();
    Task<EmployeeDto?> SaveEmployeeAsync(EmployeeSaveRequest request, int? routeId);
    Task<bool> DeleteEmployeeAsync(int id);
}
