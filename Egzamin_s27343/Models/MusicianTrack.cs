namespace Egzamin_s27343.Models;

public class MusicianTrack
{
    public int IdTrack { get; set; }
    public int IdMusician { get; set; }

    public Track Track { get; set; } = null!;
    public Musician Musician { get; set; } = null!;
}