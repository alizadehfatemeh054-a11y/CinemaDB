namespace CinemaDB.Server.Models;

public class Ticket
{
    public int TicketID { get; set; }
    public int BookingID { get; set; }
    public int ShowtimeID { get; set; }
    public int HallID { get; set; }
    public int SeatID { get; set; }

    public long PriceToman { get; set; }

    public string TicketStatus { get; set; } = string.Empty;

    public DateTime ReservedUntil { get; set; }
}