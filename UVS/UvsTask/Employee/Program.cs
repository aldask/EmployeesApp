using EmployeesApp.Commands;
using EmployeesApp.Data;
using EmployeesApp.Services;
using Microsoft.EntityFrameworkCore;

namespace EmployeesApp;

internal class Program
{
    static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            PrintUsage();
            return;
        }

        var connectionString = ConnectionStringFactory.Create();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        using var db = new AppDbContext(options);
        var service = new EmployeeService(db);

        var command = args[0];
        var optionsDict = CliArgs.Parse(args.Skip(1).ToArray());

        switch (command)
        {
            case "set-employee":
                await EmployeeCommands.SetEmployee(service, optionsDict);
                break;

            case "get-employee":
                await EmployeeCommands.GetEmployee(service, optionsDict);
                break;

            default:
                Console.WriteLine($"Unknown command: {command}");
                PrintUsage();
                break;
        }
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  set-employee --employeeId <id> --employeeName <name> --employeeSalary <salary>");
        Console.WriteLine("  get-employee --employeeId <id>");
    }
}
