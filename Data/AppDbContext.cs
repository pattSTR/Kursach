using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Models;

namespace RelaxMassage.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Service> Services => Set<Service>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Master> Masters => Set<Master>();
    public DbSet<MasterSchedule> MasterSchedules => Set<MasterSchedule>();
    public DbSet<MasterService> MasterServices => Set<MasterService>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<SalonSettings> SalonSettings => Set<SalonSettings>();
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<MasterService>()
            .HasKey(ms => new { ms.MasterId, ms.ServiceId });
        builder.Entity<MasterService>()
            .HasOne(ms => ms.Master).WithMany(m => m.MasterServices).HasForeignKey(ms => ms.MasterId);
        builder.Entity<MasterService>()
            .HasOne(ms => ms.Service).WithMany(s => s.MasterServices).HasForeignKey(ms => ms.ServiceId);

        builder.Entity<Appointment>()
            .HasOne(a => a.Client).WithMany(u => u.Appointments).HasForeignKey(a => a.ClientId);

        builder.Entity<Review>()
            .HasOne(r => r.Client).WithMany(u => u.Reviews).HasForeignKey(r => r.ClientId);

        builder.Entity<Appointment>()
            .HasOne(a => a.ClientRecord).WithMany().HasForeignKey(a => a.ClientRecordId);

        builder.Entity<Review>()
            .HasOne(r => r.ClientRecord).WithMany().HasForeignKey(r => r.ClientRecordId);

        builder.Entity<MasterSchedule>()
            .HasOne(ms => ms.Master).WithMany(m => m.Schedules).HasForeignKey(ms => ms.MasterId);

        builder.Entity<Master>()
            .HasOne(m => m.User).WithMany().HasForeignKey(m => m.UserId);

        builder.Entity<Master>()
            .HasOne(m => m.SalonSettings).WithMany().HasForeignKey(m => m.SalonSettingsId);

        builder.Entity<Appointment>()
            .Property(a => a.AppointmentTime)
            .HasConversion(
                v => v.Ticks,
                v => new TimeSpan(v));

        builder.Entity<MasterSchedule>()
            .Property(ms => ms.StartTime)
            .HasConversion(
                v => v.Ticks,
                v => new TimeSpan(v));

        builder.Entity<MasterSchedule>()
            .Property(ms => ms.EndTime)
            .HasConversion(
                v => v.Ticks,
                v => new TimeSpan(v));
    }
}
