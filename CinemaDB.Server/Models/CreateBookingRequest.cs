
namespace CinemaDB.Server.Models;

public class CreateBookingRequest
{
    public string FullName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public int ShowtimeID { get; set; }

    public int SeatID { get; set; }

    public string PaymentMethod { get; set; } = "Online";
}
