using ITSecBRestDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITSecBRestDemo.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class MoviesController(MovieContext database) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Movie>>> GetMovies([FromQuery] string? title, CancellationToken cancellationToken)
    {
        var movies = database.Movies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(title))
            movies = movies.Where(movie => movie.Title.Contains(title.Trim()));

        return await movies.OrderBy(movie => movie.Id).ToListAsync(cancellationToken);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Movie>> GetMovie(int id, CancellationToken cancellationToken)
    {
        var movie = await database.Movies.AsNoTracking().FirstOrDefaultAsync(movie => movie.Id == id, cancellationToken);
        return movie is null ? NotFound() : movie;
    }

    [HttpPost]
    public async Task<ActionResult<Movie>> Create(MovieInput input, CancellationToken cancellationToken)
    {
        if (input.ReleaseDate == DateTime.MinValue)
            return BadRequest("Enter a release date.");

        var movie = new Movie();
        Apply(input, movie);
        database.Movies.Add(movie);
        await database.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, MovieInput input, CancellationToken cancellationToken)
    {
        if (input.ReleaseDate == DateTime.MinValue)
            return BadRequest("Enter a release date.");

        var movie = await database.Movies.FindAsync([id], cancellationToken);
        if (movie is null)
            return NotFound();

        Apply(input, movie);
        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await database.Movies.Where(movie => movie.Id == id).ExecuteDeleteAsync(cancellationToken);
        return deleted == 0 ? NotFound() : NoContent();
    }

    private static void Apply(MovieInput input, Movie movie)
    {
        movie.Title = input.Title.Trim();
        movie.Genre = input.Genre.Trim();
        movie.ReleaseDate = input.ReleaseDate.Date;
    }
}
