namespace RelaxMassage.Models;

public class MasterService
{
    public int MasterId { get; set; }
    public Master? Master { get; set; }
    public int ServiceId { get; set; }
    public Service? Service { get; set; }
}
