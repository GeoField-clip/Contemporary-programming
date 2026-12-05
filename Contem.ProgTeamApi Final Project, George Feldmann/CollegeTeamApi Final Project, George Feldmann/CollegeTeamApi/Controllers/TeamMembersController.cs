using CollegeTeamApi.Data;
using CollegeTeamApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CollegeTeamApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamMembersController(AppDbContext db) : ControllerBase
{
    // Missing or zero ID returns the first five rows, ordered by primary key.
    [HttpGet]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int? id = null)
    {
        if (id is null or 0)
            return Ok(await db.TeamMembers.AsNoTracking().OrderBy(x => x.TeamMemberId).Take(5).ToListAsync());
        if (id < 0) return BadRequest("ID must not be negative.");
        var item = await db.TeamMembers.FindAsync(id.Value);
        if (item is null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TeamMember item)
    {
        item.TeamMemberId = 0; // Database generates the key.
        db.TeamMembers.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.TeamMemberId }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TeamMember item)
    {
        if (id <= 0 || (item.TeamMemberId != 0 && item.TeamMemberId != id))
            return BadRequest("Invalid or mismatched ID.");
        var existing = await db.TeamMembers.FindAsync(id);
        if (existing is null) return NotFound();
        existing.FullName = item.FullName;
        existing.Birthdate = item.Birthdate;
        existing.CollegeProgram = item.CollegeProgram;
        existing.YearInProgram = item.YearInProgram;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0) return BadRequest("ID must be positive.");
        var item = await db.TeamMembers.FindAsync(id);
        if (item is null) return NotFound();
        db.TeamMembers.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
