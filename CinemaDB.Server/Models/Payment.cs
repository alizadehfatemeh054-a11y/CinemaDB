namespace CinemaDB.Server.Models;

public class Payment
{
    public int PaymentID { get; set; }

    public int BookingID { get; set; }

    public DateTime? PaymentDate { get; set; }

    public long AmountToman { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public string PaymentStatus { get; set; } = "Pending";

    public string? TransactionReference { get; set; }
}