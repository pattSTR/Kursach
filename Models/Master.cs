using System.ComponentModel.DataAnnotations;

namespace RelaxMassage.Models;

public class Master
{
    public int Id { get; set; }
    [Required, MaxLength(200)]
    public string FullName { get; set; } = string.Empty;
    [MaxLength(200)]
    public string Specialization { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
    [MaxLength(500)]
    public string? PhotoPath { get; set; }
    public int ExperienceYears { get; set; }
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public int? SalonSettingsId { get; set; }
    public SalonSettings? SalonSettings { get; set; }
    public ICollection<MasterSchedule> Schedules { get; set; } = new List<MasterSchedule>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<MasterService> MasterServices { get; set; } = new List<MasterService>();
}
