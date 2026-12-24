
namespace CinemaDB.Server.Models;

public class Hall
{
    public int HallID { get; set; }

    public int CinemaID { get; set; }

    public string HallName { get; set; } = string.Empty;
}
