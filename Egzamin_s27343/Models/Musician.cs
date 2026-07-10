namespace Egzamin_s27343.Models;

public class Musician
{
    public int IdMusician { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Nickname { get; set; }

    public ICollection<MusicianTrack> MusicianTracks { get; set; } = new List<MusicianTrack>();
}