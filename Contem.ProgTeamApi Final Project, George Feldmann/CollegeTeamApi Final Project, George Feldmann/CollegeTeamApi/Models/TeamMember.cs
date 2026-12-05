using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CollegeTeamApi.Models;

[Table("TeamMembers")]
public class TeamMember
{
    [Key]
    public int TeamMemberId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Column(TypeName = "DATETIME")]
    public DateTime Birthdate { get; set; }

    [Required, StringLength(100)]
    public string CollegeProgram { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string YearInProgram { get; set; } = string.Empty;
}
