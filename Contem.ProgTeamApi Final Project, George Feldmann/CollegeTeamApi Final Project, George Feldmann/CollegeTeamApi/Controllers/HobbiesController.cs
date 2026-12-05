using CollegeTeamApi.Data;
using CollegeTeamApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CollegeTeamApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HobbiesController(AppDbContext db) : ControllerBase
{
    // Missing or zero ID returns the first five rows, ordered by primary key.
    [HttpGet]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int? id = null)
    {
        if (id is null or 0)
            return Ok(await db.Hobbies.AsNoTracking().OrderBy(x => x.HobbyId).Take(5).ToListAsync());
        if (id < 0) return BadRequest("ID must not be negative.");
        var item = await db.Hobbies.FindAsync(id.Value);
        if (item is null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Hobby item)
    {
        item.HobbyId = 0; // Database generates the key.
        db.Hobbies.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.HobbyId }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Hobby item)
    {
        if (id <= 0 || (item.HobbyId != 0 && item.HobbyId != id))
            return BadRequest("Invalid or mismatched ID.");
        var existing = await db.Hobbies.FindAsync(id);
        if (existing is null) return NotFound();
        existing.HobbyName = item.HobbyName;
        existing.Category = item.Category;
        existing.SkillLevel = item.SkillLevel;
        existing.HoursPerWeek = item.HoursPerWeek;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0) return BadRequest("ID must be positive.");
        var item = await db.Hobbies.FindAsync(id);
        if (item is null) return NotFound();
        db.Hobbies.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
