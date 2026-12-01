using EmployeeManagerApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>()
            .Property(employee => employee.Salary)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, FullName = "Juan Dela Cruz", Department = "Information Technology", Salary = 55000m },
            new Employee { Id = 2, FullName = "Maria Santos", Department = "Human Resources", Salary = 48000m });
    }
}
