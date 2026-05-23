using Microsoft.EntityFrameworkCore;
using LeaveManagement.Models;

namespace LeaveManagement.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Required Unique Index constraint on Leave Balances
        modelBuilder.Entity<LeaveBalance>()
            .HasIndex(b => new { b.EmployeeId, b.LeaveTypeId, b.Year })
            .IsUnique();

        // Seed Users (Alice and Bob)
        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Email = "alice@example.com", PasswordHash = "hashed_alice_pass", FullName = "Alice Gupta", Role = "Employee" },
            new User { UserId = 2, Email = "bob.manager@example.com", PasswordHash = "hashed_bob_pass", FullName = "Bob Singh", Role = "Manager" }
        );

        // Seed Leave Types
        modelBuilder.Entity<LeaveType>().HasData(
            new LeaveType { LeaveTypeId = 1, Name = "Annual", DefaultEntitlementDaysPerYear = 18 },
            new LeaveType { LeaveTypeId = 2, Name = "Sick", DefaultEntitlementDaysPerYear = 12 },
            new LeaveType { LeaveTypeId = 3, Name = "Unpaid", DefaultEntitlementDaysPerYear = 0 }
        );

        // Seed Leave Balances for Alice
        modelBuilder.Entity<LeaveBalance>().HasData(
            new LeaveBalance { LeaveBalanceId = 1, EmployeeId = 1, LeaveTypeId = 1, Year = 2025, EntitlementDays = 18, UsedDays = 2 }
        );
    }
}