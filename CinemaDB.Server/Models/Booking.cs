namespace CinemaDB.Server.Models;

public class Booking
{
    public int BookingID { get; set; }

    public int CustomerID { get; set; }

    public DateTime BookingDate { get; set; }

    public string BookingStatus { get; set; } = "Pending";
}