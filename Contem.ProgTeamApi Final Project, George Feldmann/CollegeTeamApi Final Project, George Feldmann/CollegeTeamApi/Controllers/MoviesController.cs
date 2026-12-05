using CollegeTeamApi.Data;
using CollegeTeamApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CollegeTeamApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController(AppDbContext db) : ControllerBase
{
    // Missing or zero ID returns the first five rows, ordered by primary key.
    [HttpGet]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int? id = null)
    {
        if (id is null or 0)
            return Ok(await db.Movies.AsNoTracking().OrderBy(x => x.MovieId).Take(5).ToListAsync());
        if (id < 0) return BadRequest("ID must not be negative.");
        var item = await db.Movies.FindAsync(id.Value);
        if (item is null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Movie item)
    {
        item.MovieId = 0; // Database generates the key.
        db.Movies.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.MovieId }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Movie item)
    {
        if (id <= 0 || (item.MovieId != 0 && item.MovieId != id))
            return BadRequest("Invalid or mismatched ID.");
        var existing = await db.Movies.FindAsync(id);
        if (existing is null) return NotFound();
        existing.Title = item.Title;
        existing.Genre = item.Genre;
        existing.ReleaseYear = item.ReleaseYear;
        existing.Rating = item.Rating;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0) return BadRequest("ID must be positive.");
        var item = await db.Movies.FindAsync(id);
        if (item is null) return NotFound();
        db.Movies.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
