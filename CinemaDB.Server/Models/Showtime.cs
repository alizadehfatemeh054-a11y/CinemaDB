namespace CinemaDB.Server.Models;

public class Showtime
{
    public int ShowtimeID { get; set; }
    public int MovieID { get; set; }
    public int HallID { get; set; }
    public DateTime ShowDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public long TicketPrice { get; set; }
}