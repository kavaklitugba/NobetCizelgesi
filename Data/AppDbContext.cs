using Microsoft.EntityFrameworkCore;
using NobetCizelgesi.Models;

namespace NobetCizelgesi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<WorkSchedule> WorkSchedules => Set<WorkSchedule>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<GeneralSettings> GeneralSettings => Set<GeneralSettings>();
    public DbSet<MesaiciAssignment> MesaiciAssignments => Set<MesaiciAssignment>();
    public DbSet<OvertimeAssignment> OvertimeAssignments => Set<OvertimeAssignment>();
    public DbSet<PublicHoliday> PublicHolidays => Set<PublicHoliday>();
    public DbSet<WorkArea> WorkAreas => Set<WorkArea>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.Username).HasMaxLength(60).IsRequired();
            e.Property(x => x.HospitalName).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<Employee>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.Name });
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasOne(x => x.User)
             .WithMany(x => x.Employees)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkSchedule>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.EmployeeId, x.Date }).IsUnique();
            e.HasOne(x => x.Employee)
             .WithMany(x => x.Schedules)
             .HasForeignKey(x => x.EmployeeId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LeaveRequest>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.Year, x.Month });
            e.HasOne(x => x.Employee)
             .WithMany(x => x.LeaveRequests)
             .HasForeignKey(x => x.EmployeeId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MesaiciAssignment>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.EmployeeId, x.Year, x.Month }).IsUnique();
            e.HasOne(x => x.Employee)
             .WithMany(x => x.MesaiciAssignments)
             .HasForeignKey(x => x.EmployeeId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OvertimeAssignment>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.EmployeeId, x.Year, x.Month }).IsUnique();
            e.HasOne(x => x.Employee)
             .WithMany(x => x.OvertimeAssignments)
             .HasForeignKey(x => x.EmployeeId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GeneralSettings>(e =>
        {
            e.HasIndex(x => x.UserId).IsUnique();
        });

        modelBuilder.Entity<PublicHoliday>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.Date });
        });

        modelBuilder.Entity<WorkArea>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.SortOrder });
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Color).HasMaxLength(20);
        });
    }
}
