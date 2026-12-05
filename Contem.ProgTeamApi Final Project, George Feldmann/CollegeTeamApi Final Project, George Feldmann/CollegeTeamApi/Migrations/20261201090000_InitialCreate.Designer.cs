using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using CollegeTeamApi.Data;

#nullable disable
namespace CollegeTeamApi.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261201090000_InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.14");
        modelBuilder.Entity("CollegeTeamApi.Models.BreakfastFood", b =>
        {
            b.Property<int>("BreakfastFoodId").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("FoodName").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            b.Property<string>("Category").IsRequired().HasMaxLength(50).HasColumnType("TEXT");
            b.Property<int>("Calories").HasColumnType("INTEGER");
            b.Property<int>("Rating").HasColumnType("INTEGER");
            b.HasKey("BreakfastFoodId");
            b.ToTable("BreakfastFoods");
            b.HasData(
                new { BreakfastFoodId = 1, FoodName = "Pancakes", Category = "Grain", Calories = 350, Rating = 9 },
                new { BreakfastFoodId = 2, FoodName = "Scrambled Eggs", Category = "Protein", Calories = 200, Rating = 8 },
                new { BreakfastFoodId = 3, FoodName = "Oatmeal", Category = "Grain", Calories = 150, Rating = 7 },
                new { BreakfastFoodId = 4, FoodName = "Waffles", Category = "Grain", Calories = 300, Rating = 9 },
                new { BreakfastFoodId = 5, FoodName = "Yogurt", Category = "Dairy", Calories = 120, Rating = 8 },
                new { BreakfastFoodId = 6, FoodName = "Avocado Toast", Category = "Grain", Calories = 250, Rating = 8 }
            );
        });

        modelBuilder.Entity("CollegeTeamApi.Models.Hobby", b =>
        {
            b.Property<int>("HobbyId").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("HobbyName").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            b.Property<string>("Category").IsRequired().HasMaxLength(50).HasColumnType("TEXT");
            b.Property<string>("SkillLevel").IsRequired().HasMaxLength(30).HasColumnType("TEXT");
            b.Property<int>("HoursPerWeek").HasColumnType("INTEGER");
            b.HasKey("HobbyId");
            b.ToTable("Hobbies");
            b.HasData(
                new { HobbyId = 1, HobbyName = "Photography", Category = "Creative", SkillLevel = "Beginner", HoursPerWeek = 4 },
                new { HobbyId = 2, HobbyName = "Basketball", Category = "Sports", SkillLevel = "Intermediate", HoursPerWeek = 5 },
                new { HobbyId = 3, HobbyName = "Reading", Category = "Leisure", SkillLevel = "Intermediate", HoursPerWeek = 3 },
                new { HobbyId = 4, HobbyName = "Cooking", Category = "Creative", SkillLevel = "Beginner", HoursPerWeek = 4 },
                new { HobbyId = 5, HobbyName = "Gaming", Category = "Leisure", SkillLevel = "Advanced", HoursPerWeek = 6 },
                new { HobbyId = 6, HobbyName = "Hiking", Category = "Outdoor", SkillLevel = "Beginner", HoursPerWeek = 2 }
            );
        });

        modelBuilder.Entity("CollegeTeamApi.Models.Movie", b =>
        {
            b.Property<int>("MovieId").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Title").IsRequired().HasMaxLength(150).HasColumnType("TEXT");
            b.Property<string>("Genre").IsRequired().HasMaxLength(50).HasColumnType("TEXT");
            b.Property<int>("ReleaseYear").HasColumnType("INTEGER");
            b.Property<int>("Rating").HasColumnType("INTEGER");
            b.HasKey("MovieId");
            b.ToTable("Movies");
            b.HasData(
                new { MovieId = 1, Title = "Interstellar", Genre = "Science Fiction", ReleaseYear = 2014, Rating = 10 },
                new { MovieId = 2, Title = "Inception", Genre = "Science Fiction", ReleaseYear = 2010, Rating = 9 },
                new { MovieId = 3, Title = "Finding Nemo", Genre = "Animation", ReleaseYear = 2003, Rating = 9 },
                new { MovieId = 4, Title = "The Dark Knight", Genre = "Action", ReleaseYear = 2008, Rating = 10 },
                new { MovieId = 5, Title = "The Princess Bride", Genre = "Adventure", ReleaseYear = 1987, Rating = 8 },
                new { MovieId = 6, Title = "Toy Story", Genre = "Animation", ReleaseYear = 1995, Rating = 9 }
            );
        });

        modelBuilder.Entity("CollegeTeamApi.Models.TeamMember", b =>
        {
            b.Property<int>("TeamMemberId").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("FullName").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            b.Property<DateTime>("Birthdate").HasColumnType("DATETIME");
            b.Property<string>("CollegeProgram").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            b.Property<string>("YearInProgram").IsRequired().HasMaxLength(30).HasColumnType("TEXT");
            b.HasKey("TeamMemberId");
            b.ToTable("TeamMembers");
            b.HasData(
                new { TeamMemberId = 1, FullName = "Jordan Ellis", Birthdate = new DateTime(2005, 4, 12), CollegeProgram = "Computer Information Systems", YearInProgram = "Junior" },
                new { TeamMemberId = 2, FullName = "Taylor Morgan", Birthdate = new DateTime(2007, 9, 23), CollegeProgram = "Software Development", YearInProgram = "Sophomore" }
            );
        });
    }
}
