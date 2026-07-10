using Egzamin_s27343.Data;
using Egzamin_s27343.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Egzamin_s27343.Services;

public class AlbumService : IAlbumService
{
    private readonly MusicDbContext _context;

    public AlbumService(MusicDbContext context)
    {
        _context = context;
    }

    public async Task<AlbumDetailsDto?> GetAlbumAsync(int id)
    {
        return await _context.Albums
            .AsNoTracking()
            .Where(album => album.IdAlbum == id)
            .Select(album => new AlbumDetailsDto
            {
                IdAlbum = album.IdAlbum,
                AlbumName = album.AlbumName,
                PublishDate = album.PublishDate,
                MusicLabel = album.MusicLabel.Name,
                Tracks = album.Tracks
                    .OrderBy(track => track.Duration)
                    .Select(track => new TrackDto
                    {
                        IdTrack = track.IdTrack,
                        TrackName = track.TrackName,
                        Duration = track.Duration
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }
}