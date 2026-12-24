
namespace CinemaDB.Server.Models;

public class Movie
{
    public int MovieID { get; set; }

    public string Title { get; set; } = string.Empty;

    public int? Duration { get; set; }

    public short? ReleaseYear { get; set; }

    public string? Director { get; set; }

    public string? Description { get; set; }

    public string? AgeRating { get; set; }
}
