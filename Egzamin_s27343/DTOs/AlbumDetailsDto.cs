namespace Egzamin_s27343.DTOs;

public class AlbumDetailsDto
{
    public int IdAlbum { get; set; }
    public string AlbumName { get; set; } = string.Empty;
    public DateTime PublishDate { get; set; }
    public string MusicLabel { get; set; } = string.Empty;
    public List<TrackDto> Tracks { get; set; } = new();
}