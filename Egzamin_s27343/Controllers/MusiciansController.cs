using Egzamin_s27343.Services;
using Microsoft.AspNetCore.Mvc;

namespace Egzamin_s27343.Controllers;

[ApiController]
[Route("api/musicians")]
public class MusiciansController : ControllerBase
{
    private readonly IMusicianService _musicianService;

    public MusiciansController(IMusicianService musicianService)
    {
        _musicianService = musicianService;
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMusician(int id)
    {
        var result = await _musicianService.DeleteMusicianAsync(id);

        return result switch
        {
            DeleteMusicianResult.Deleted => NoContent(),
            DeleteMusicianResult.NotFound => NotFound(),
            DeleteMusicianResult.HasTracksOnAlbums => Conflict(new
            {
                message = "Cannot delete musician. Musician is associated with tracks that are already on albums."
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}