using Egzamin_s27343.Services;
using Microsoft.AspNetCore.Mvc;

namespace Egzamin_s27343.Controllers;

[ApiController]
[Route("api/albums")]
public class AlbumsController : ControllerBase
{
    private readonly IAlbumService _albumService;

    public AlbumsController(IAlbumService albumService)
    {
        _albumService = albumService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAlbum(int id)
    {
        var album = await _albumService.GetAlbumAsync(id);

        if (album == null)
        {
            return NotFound();
        }

        return Ok(album);
    }
}