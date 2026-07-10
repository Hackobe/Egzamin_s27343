namespace Egzamin_s27343.Models;

public class Album
{
    public int IdAlbum { get; set; }
    public string AlbumName { get; set; } = string.Empty;
    public DateTime PublishDate { get; set; }
    public int IdMusicLabel { get; set; }

    public MusicLabel MusicLabel { get; set; } = null!;
    public ICollection<Track> Tracks { get; set; } = new List<Track>();
}