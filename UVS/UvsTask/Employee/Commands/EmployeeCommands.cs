using EmployeesApp.Services;

namespace EmployeesApp.Commands;

public static class EmployeeCommands
{
    public static async Task SetEmployee(
        IEmployeeService service,
        Dictionary<string, string> options)
    {
        var id = CliArgs.GetInt(options, "--employeeId");
        var name = CliArgs.GetString(options, "--employeeName");
        var salary = CliArgs.GetInt(options, "--employeeSalary");

        await service.SetEmployeeAsync(id, name, salary);
        Console.WriteLine("OK");
    }

    public static async Task GetEmployee(
        IEmployeeService service,
        Dictionary<string, string> options)
    {
        var id = CliArgs.GetInt(options, "--employeeId");

        var employee = await service.GetEmployeeAsync(id);
        if (employee == null)
        {
            Console.WriteLine("Employee not found");
            return;
        }

        Console.WriteLine($"employeeId: {employee.EmployeeId}");
        Console.WriteLine($"employeeName: {employee.EmployeeName}");
        Console.WriteLine($"employeeSalary: {employee.EmployeeSalary}");
    }
}
