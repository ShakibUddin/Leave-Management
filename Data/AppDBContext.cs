using Microsoft.EntityFrameworkCore;
using LeaveManagement.Entities;

namespace LeaveManagement.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<User> Users { get; set; }
}