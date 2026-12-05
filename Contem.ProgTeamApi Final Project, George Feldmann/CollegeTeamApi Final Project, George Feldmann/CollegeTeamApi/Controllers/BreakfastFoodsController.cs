using CollegeTeamApi.Data;
using CollegeTeamApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CollegeTeamApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BreakfastFoodsController(AppDbContext db) : ControllerBase
{
    // Missing or zero ID returns the first five rows, ordered by primary key.
    [HttpGet]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int? id = null)
    {
        if (id is null or 0)
            return Ok(await db.BreakfastFoods.AsNoTracking().OrderBy(x => x.BreakfastFoodId).Take(5).ToListAsync());
        if (id < 0) return BadRequest("ID must not be negative.");
        var item = await db.BreakfastFoods.FindAsync(id.Value);
        if (item is null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(BreakfastFood item)
    {
        item.BreakfastFoodId = 0; // Database generates the key.
        db.BreakfastFoods.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.BreakfastFoodId }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BreakfastFood item)
    {
        if (id <= 0 || (item.BreakfastFoodId != 0 && item.BreakfastFoodId != id))
            return BadRequest("Invalid or mismatched ID.");
        var existing = await db.BreakfastFoods.FindAsync(id);
        if (existing is null) return NotFound();
        existing.FoodName = item.FoodName;
        existing.Category = item.Category;
        existing.Calories = item.Calories;
        existing.Rating = item.Rating;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0) return BadRequest("ID must be positive.");
        var item = await db.BreakfastFoods.FindAsync(id);
        if (item is null) return NotFound();
        db.BreakfastFoods.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
