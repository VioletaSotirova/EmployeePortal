using EmployeePortal.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<LeaveType> LeaveTypes { get; set; } = null!;
        public DbSet<LeaveRequest> LeaveRequests { get; set; } = null!;
        public DbSet<Salary> Salaries { get; set; } = null!;
        public DbSet<Bonus> Bonuses { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<BonusType> BonusTypes { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;
        public DbSet<EmployeeLeaveSummary> EmployeeLeavesSummary { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<EmployeeLeaveSummary>()
                .HasOne(e => e.ApplicationUser)
                .WithMany(u => u.LeaveSummaries)
                .HasForeignKey(e => e.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<EmployeeLeaveSummary>()
                .HasOne(e => e.LeaveType)
                .WithMany(t => t.LeaveSummaries)
                .HasForeignKey(e => e.LeaveTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<EmployeeLeaveSummary>()
                .HasIndex(ls => new { ls.ApplicationUserId, ls.LeaveTypeId, ls.Year })
                .IsUnique();

            builder.Entity<Bonus>()
                .HasOne(b => b.Salary)
                .WithMany(s => s.Bonuses)
                .HasForeignKey(b => b.SalaryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Bonus>()
                .HasOne(b => b.BonusType)
                .WithMany(bt => bt.Bonuses)
                .HasForeignKey(b => b.BonusTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // One line per bonus type per monthly salary (e.g. Easter + monthly in same month is OK; duplicate type is not).
            builder.Entity<Bonus>()
                .HasIndex(b => new { b.SalaryId, b.BonusTypeId })
                .IsUnique();

            builder.Entity<BonusType>()
                .HasIndex(bt => bt.Name)
                .IsUnique();

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Department)
                .WithMany(d => d.Users)
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            // One salary entry per employee per month; SalaryMonth is normalized to first day of month.
            builder.Entity<Salary>()
                .HasIndex(s => new { s.EmployeeId, s.SalaryMonth })
                .IsUnique();

            builder.Entity<Salary>()
                .Property(s => s.BaseSalary)
                .HasPrecision(18, 2);

            builder.Entity<Salary>()
                .Property(s => s.TotalBonus)
                .HasPrecision(18, 2);

            builder.Entity<Bonus>()
                .Property(b => b.Amount)
                .HasPrecision(18, 2);

            builder.Entity<LeaveRequest>()
                .Property(lr => lr.Status)
                .HasConversion<string>();

            builder.Entity<Notification>()
                .Property(n => n.Type)
                .HasConversion<string>();

            builder.Entity<LeaveRequest>()
                .HasOne(lr => lr.Employee)
                .WithMany(u => u.LeaveRequests)
                .HasForeignKey(lr => lr.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<LeaveRequest>()
                .HasOne(lr => lr.ReviewedByHr)
                .WithMany(u => u.LeaveRequestsReviewed)
                .HasForeignKey(lr => lr.ReviewedByHrId)
                .OnDelete(DeleteBehavior.NoAction);

            // NoAction: SQL Server forbids multiple cascade paths (RecipientId already cascades to AspNetUsers).
            builder.Entity<Notification>()
                .HasOne(n => n.Sender)
                .WithMany(u => u.SentNotifications)
                .HasForeignKey(n => n.SenderId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}

