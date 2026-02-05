# Employee App

This project is a simple **.NET 6 application** that uses
**Entity Framework Core (ORM)** to set and get employee data from a
**PostgreSQL database** running in Docker.

The repository also contains helper scripts provided with the task to
set up the database schema and verify the submission.

------------------------------------------------------------------------

## Prerequisites

-   .NET SDK 6.0 or later
-   Docker Desktop
-   PowerShell (Windows)

------------------------------------------------------------------------

## Project Structure

    EmployeesApp/
    ├── EmployeesApp.sln
    ├── EmployeesApp/
    ├── UVS/
    │   ├── DatabaseSchema/
    │   ├── setUpDatabase.ps1
    │   ├── verifySubmission.ps1
    │   └── UvsTask/
    │       └── Employee/
    │           └── Employee.csproj

------------------------------------------------------------------------

## Running the Database

Open PowerShell and navigate to the `UVS` folder:

``` powershell
cd EmployeesApp\UVS
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\setUpDatabase.ps1
```

Leave this window open while working. It keeps the database running.

------------------------------------------------------------------------

## Running the Application

Open a **second PowerShell window** and set the required environment
variables:

``` powershell
$Env:UvsTaskPassword="guest"
$Env:UvsTaskDatabase="uvsproject"
$Env:UvsTaskPort="7777"
```

Navigate to the application project:

``` powershell
cd EmployeesApp\UVS\UvsTask\Employee
```

### Set an employee

``` powershell
dotnet run set-employee --employeeId 1 --employeeName John --employeeSalary 123
```

Expected output:

    OK

### Get an employee

``` powershell
dotnet run get-employee --employeeId 1
```

Expected output:

    employeeId: 1
    employeeName: John
    employeeSalary: 123

------------------------------------------------------------------------

## Verifying the Submission

From the `UVS` folder:

``` powershell
.\verifySubmission.ps1
```

The script runs the required commands and verifies the output
automatically.

------------------------------------------------------------------------

## Notes

-   The application targets **.NET 6.0** as required by the task.
-   Warnings about .NET 6 being out of support can be safely ignored.
-   Database configuration is read from environment variables.
