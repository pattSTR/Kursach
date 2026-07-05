using System.ComponentModel.DataAnnotations;

namespace RelaxMassage.Models;

public class SalonSettings
{
    public int Id { get; set; }
    [MaxLength(200)]
    public string SalonName { get; set; } = "RelaxMassage";
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
    public int SlotBlockMinutes { get; set; } = 10;
    public int CancelBeforeHours { get; set; } = 2;
}
