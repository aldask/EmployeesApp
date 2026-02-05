using EmployeesApp.Models;

namespace EmployeesApp.Services;

public interface IEmployeeService
{
    Task SetEmployeeAsync(int employeeId, string employeeName, int employeeSalary);
    Task<Employee?> GetEmployeeAsync(int employeeId);
}
