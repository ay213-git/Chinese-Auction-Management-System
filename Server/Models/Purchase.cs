using EF_core.Models;
using projectApi.Models;


public class Purchase
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }  = null!;
    public int GiftId { get; set; }
    public Gift Gift { get; set; } = null!;
    public int Quantity { get; set; }
    public bool IsConfirmed { get; set; } = false;
    public DateTime? ConfirmedDate { get; set; } // תאריך אישור, יכול להיות null עד לאישור
}
