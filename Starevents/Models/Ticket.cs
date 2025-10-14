using Starevents.Models;

public class Ticket
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string? UserId { get; set; }
    public string? QRCodePath { get; set; }
    public DateTime BookingDate { get; set; }
    public string? Status { get; set; }
    public string? PromoCode { get; set; } // <-- Add this line!

    public virtual Event Event { get; set; } = default!;
    public virtual ApplicationUser? User { get; set; }
    public virtual Payment? Payment { get; set; }
}