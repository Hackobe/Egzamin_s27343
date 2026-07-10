using Egzamin_s27343.Data;
using Microsoft.EntityFrameworkCore;

namespace Egzamin_s27343.Services;

public class MusicianService : IMusicianService
{
    private readonly MusicDbContext _context;

    public MusicianService(MusicDbContext context)
    {
        _context = context;
    }

    public async Task<DeleteMusicianResult> DeleteMusicianAsync(int id)
    {
        var musician = await _context.Musicians
            .Include(m => m.MusicianTracks)
            .ThenInclude(mt => mt.Track)
            .FirstOrDefaultAsync(m => m.IdMusician == id);

        if (musician == null)
        {
            return DeleteMusicianResult.NotFound;
        }

        var hasTrackOnAlbum = musician.MusicianTracks
            .Any(mt => mt.Track.IdMusicAlbum != null);

        if (hasTrackOnAlbum)
        {
            return DeleteMusicianResult.HasTracksOnAlbums;
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.MusicianTracks.RemoveRange(musician.MusicianTracks);
        _context.Musicians.Remove(musician);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return DeleteMusicianResult.Deleted;
    }
}