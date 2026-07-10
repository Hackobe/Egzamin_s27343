using Egzamin_s27343.DTOs;

namespace Egzamin_s27343.Services;

public interface IAlbumService
{
    Task<AlbumDetailsDto?> GetAlbumAsync(int id);
}