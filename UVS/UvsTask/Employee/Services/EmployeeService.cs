using EmployeesApp.Data;
using EmployeesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeesApp.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _db;

    public EmployeeService(AppDbContext db)
    {
        _db = db;
    }

    public async Task SetEmployeeAsync(int employeeId, string employeeName, int employeeSalary)
    {
        var existing = await _db.Employees
            .SingleOrDefaultAsync(e => e.EmployeeId == employeeId);

        if (existing == null)
        {
            var employee = new Employee
            {
                EmployeeId = employeeId,
                EmployeeName = employeeName,
                EmployeeSalary = employeeSalary
            };

            _db.Employees.Add(employee);
        }
        else
        {
            existing.EmployeeName = employeeName;
            existing.EmployeeSalary = employeeSalary;
        }

        await _db.SaveChangesAsync();
    }

    public async Task<Employee?> GetEmployeeAsync(int employeeId)
    {
        return await _db.Employees
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.EmployeeId == employeeId);
    }
}
