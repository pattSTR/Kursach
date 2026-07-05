using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace RelaxMassage.Models;

public enum AppointmentStatus
{
    New = 0,
    Confirmed = 1,
    Completed = 2,
    Cancelled = 3
}

public class Appointment
{
    public int Id { get; set; }
    public string? ClientId { get; set; }
    public ApplicationUser? Client { get; set; }
    [MaxLength(200)]
    public string? GuestName { get; set; }
    [MaxLength(20)]
    public string? GuestPhone { get; set; }
    public int ServiceId { get; set; }
    public Service? Service { get; set; }
    public int MasterId { get; set; }
    public Master? Master { get; set; }
    public DateTime AppointmentDate { get; set; }
    public TimeSpan AppointmentTime { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.New;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? ClientRecordId { get; set; }
    public Client? ClientRecord { get; set; }
    [MaxLength(1000)]
    public string? Comment { get; set; }
}
