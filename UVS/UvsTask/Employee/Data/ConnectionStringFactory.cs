namespace EmployeesApp.Data;

public static class ConnectionStringFactory
{
    public static string Create()
    {
        var password = Environment.GetEnvironmentVariable("UvsTaskPassword")
            ?? throw new InvalidOperationException("Missing env var: UvsTaskPassword");

        var database = Environment.GetEnvironmentVariable("UvsTaskDatabase")
            ?? throw new InvalidOperationException("Missing env var: UvsTaskDatabase");

        var port = Environment.GetEnvironmentVariable("UvsTaskPort")
            ?? throw new InvalidOperationException("Missing env var: UvsTaskPort");

        return $"Server=localhost;User ID=postgres;Password={password};Port={port};Database={database};";
    }
}