using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CollegeTeamApi.Models;

[Table("BreakfastFoods")]
public class BreakfastFood
{
    [Key]
    public int BreakfastFoodId { get; set; }

    [Required, StringLength(100)]
    public string FoodName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(0, 5000)]
    public int Calories { get; set; }

    [Range(1, 10)]
    public int Rating { get; set; }
}
