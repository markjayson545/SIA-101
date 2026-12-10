using ITSecBRestDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ITSecBRestDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DirectorsController(MovieContext database) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Director>>> GetDirectors(CancellationToken ct)
    {
        return await database.Directors.AsNoTracking().OrderBy(d => d.Id).ToListAsync(ct);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Director>> GetDirector(int id, CancellationToken ct)
    {
        var director = await database.Directors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct);
        return director is null ? NotFound() : director;
    }

    [HttpPost]
    public async Task<ActionResult<Director>> Create(DirectorInput input, CancellationToken ct)
    {
        var director = new Director { Name = input.Name.Trim() };
        database.Directors.Add(director);
        await database.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetDirector), new { id = director.Id }, director);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DirectorInput input, CancellationToken ct)
    {
        var director = await database.Directors.FindAsync([id], ct);
        if (director is null) return NotFound();
        director.Name = input.Name.Trim();
        try
        {
            await database.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await database.Directors.Where(d => d.Id == id).ExecuteDeleteAsync(ct);
        return deleted == 0 ? NotFound() : NoContent();
    }
}

public record DirectorInput([Required, StringLength(100)] string Name);
