using CollegeTeamApi.Models;
using Microsoft.EntityFrameworkCore;
namespace CollegeTeamApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Hobby> Hobbies => Set<Hobby>();
    public DbSet<BreakfastFood> BreakfastFoods => Set<BreakfastFood>();
    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<TeamMember>().HasData(
            new TeamMember { TeamMemberId = 1, FullName = "George Feldmann", Birthdate = new DateTime(1999, 1, 12), CollegeProgram = "Computer Information Systems", YearInProgram = "Senior" },
            new TeamMember { TeamMemberId = 2, FullName = "Taylor Morgan", Birthdate = new DateTime(2007, 9, 23), CollegeProgram = "Software Development", YearInProgram = "Sophomore" });
        modelBuilder.Entity<Hobby>().HasData(
            new Hobby { HobbyId = 1, HobbyName = "Photography", Category = "Creative", SkillLevel = "Beginner", HoursPerWeek = 4 },
            new Hobby { HobbyId = 2, HobbyName = "Basketball", Category = "Sports", SkillLevel = "Intermediate", HoursPerWeek = 5 },
            new Hobby { HobbyId = 3, HobbyName = "Reading", Category = "Leisure", SkillLevel = "Intermediate", HoursPerWeek = 3 },
            new Hobby { HobbyId = 4, HobbyName = "Cooking", Category = "Creative", SkillLevel = "Beginner", HoursPerWeek = 4 },
            new Hobby { HobbyId = 5, HobbyName = "Gaming", Category = "Leisure", SkillLevel = "Advanced", HoursPerWeek = 6 },
            new Hobby { HobbyId = 6, HobbyName = "Hiking", Category = "Outdoor", SkillLevel = "Beginner", HoursPerWeek = 2 });
        modelBuilder.Entity<BreakfastFood>().HasData(
            new BreakfastFood { BreakfastFoodId = 1, FoodName = "Pancakes", Category = "Grain", Calories = 350, Rating = 9 },
            new BreakfastFood { BreakfastFoodId = 2, FoodName = "Scrambled Eggs", Category = "Protein", Calories = 200, Rating = 8 },
            new BreakfastFood { BreakfastFoodId = 3, FoodName = "Oatmeal", Category = "Grain", Calories = 150, Rating = 7 },
            new BreakfastFood { BreakfastFoodId = 4, FoodName = "Waffles", Category = "Grain", Calories = 300, Rating = 9 },
            new BreakfastFood { BreakfastFoodId = 5, FoodName = "Yogurt", Category = "Dairy", Calories = 120, Rating = 8 },
            new BreakfastFood { BreakfastFoodId = 6, FoodName = "Avocado Toast", Category = "Grain", Calories = 250, Rating = 8 });
        modelBuilder.Entity<Movie>().HasData(
            new Movie { MovieId = 1, Title = "Interstellar", Genre = "Science Fiction", ReleaseYear = 2014, Rating = 10 },
            new Movie { MovieId = 2, Title = "Inception", Genre = "Science Fiction", ReleaseYear = 2010, Rating = 9 },
            new Movie { MovieId = 3, Title = "Finding Nemo", Genre = "Animation", ReleaseYear = 2003, Rating = 9 },
            new Movie { MovieId = 4, Title = "The Dark Knight", Genre = "Action", ReleaseYear = 2008, Rating = 10 },
            new Movie { MovieId = 5, Title = "The Princess Bride", Genre = "Adventure", ReleaseYear = 1987, Rating = 8 },
            new Movie { MovieId = 6, Title = "Toy Story", Genre = "Animation", ReleaseYear = 1995, Rating = 9 });
    }
}
