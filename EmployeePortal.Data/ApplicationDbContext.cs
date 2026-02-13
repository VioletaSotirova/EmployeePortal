using EmployeePortal.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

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
        }
    }
}

