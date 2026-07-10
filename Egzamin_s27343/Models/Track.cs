namespace Egzamin_s27343.Models;

public class Track
{
    public int IdTrack { get; set; }
    public string TrackName { get; set; } = string.Empty;
    public double Duration { get; set; }
    public int? IdMusicAlbum { get; set; }

    public Album? MusicAlbum { get; set; }
    public ICollection<MusicianTrack> MusicianTracks { get; set; } = new List<MusicianTrack>();
}