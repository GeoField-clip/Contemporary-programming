using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CollegeTeamApi.Models;

[Table("Hobbies")]
public class Hobby
{
    [Key]
    public int HobbyId { get; set; }

    [Required, StringLength(100)]
    public string HobbyName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string SkillLevel { get; set; } = string.Empty;

    [Range(0, 168)]
    public int HoursPerWeek { get; set; }
}
