
namespace CinemaDB.Server.Models;

public class Cinema
{
    public int CinemaID { get; set; }

    public string CinemaName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string? Phone { get; set; }
}
