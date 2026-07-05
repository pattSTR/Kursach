using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RelaxMassage.Models;

public class Review
{
    public int Id { get; set; }
    public string? ClientId { get; set; }
    public ApplicationUser? Client { get; set; }
    public int? MasterId { get; set; }
    public Master? Master { get; set; }
    public int? ServiceId { get; set; }
    public Service? Service { get; set; }
    [Range(1, 5)]
    public int Rating { get; set; }
    [MaxLength(2000)]
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsApproved { get; set; } = false;

    public int? ClientRecordId { get; set; }
    public Client? ClientRecord { get; set; }
}
