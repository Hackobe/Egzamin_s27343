namespace Egzamin_s27343.Models;

public class MusicLabel
{
    public int IdMusicLabel { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Album> Albums { get; set; } = new List<Album>();
}