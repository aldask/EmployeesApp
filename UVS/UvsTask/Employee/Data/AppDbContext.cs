using Microsoft.EntityFrameworkCore;
using EmployeesApp.Models;

namespace EmployeesApp.Data;

public class AppDbContext : DbContext
{
    public DbSet<Employee> Employees => Set<Employee>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("employees");

            entity.HasKey(e => e.EmployeeId);

            entity.Property(e => e.EmployeeId)
                  .HasColumnName("employeeid");

            entity.Property(e => e.EmployeeName)
                  .HasColumnName("employeename")
                  .IsRequired();

            entity.Property(e => e.EmployeeSalary)
                  .HasColumnName("employeesalary")
                  .IsRequired();
        });
    }
}
