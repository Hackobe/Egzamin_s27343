namespace Egzamin_s27343.Services;

public interface IMusicianService
{
    Task<DeleteMusicianResult> DeleteMusicianAsync(int id);
}