using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using CollegeTeamApi.Data;

#nullable disable
namespace CollegeTeamApi.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "BreakfastFoods",
            columns: table => new
            {
                BreakfastFoodId = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                FoodName = table.Column<string>(type: "TEXT", nullable: false, maxLength: 100),
                Category = table.Column<string>(type: "TEXT", nullable: false, maxLength: 50),
                Calories = table.Column<int>(type: "INTEGER", nullable: false),
                Rating = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_BreakfastFoods", x => x.BreakfastFoodId));

        migrationBuilder.InsertData(
            table: "BreakfastFoods",
            columns: new[] { "BreakfastFoodId", "FoodName", "Category", "Calories", "Rating" },
            values: new object[,]
            {
                { 1, "Pancakes", "Grain", 350, 9 },
                { 2, "Scrambled Eggs", "Protein", 200, 8 },
                { 3, "Oatmeal", "Grain", 150, 7 },
                { 4, "Waffles", "Grain", 300, 9 },
                { 5, "Yogurt", "Dairy", 120, 8 },
                { 6, "Avocado Toast", "Grain", 250, 8 }
            });

        migrationBuilder.CreateTable(
            name: "Hobbies",
            columns: table => new
            {
                HobbyId = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                HobbyName = table.Column<string>(type: "TEXT", nullable: false, maxLength: 100),
                Category = table.Column<string>(type: "TEXT", nullable: false, maxLength: 50),
                SkillLevel = table.Column<string>(type: "TEXT", nullable: false, maxLength: 30),
                HoursPerWeek = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Hobbies", x => x.HobbyId));

        migrationBuilder.InsertData(
            table: "Hobbies",
            columns: new[] { "HobbyId", "HobbyName", "Category", "SkillLevel", "HoursPerWeek" },
            values: new object[,]
            {
                { 1, "Photography", "Creative", "Beginner", 4 },
                { 2, "Basketball", "Sports", "Intermediate", 5 },
                { 3, "Reading", "Leisure", "Intermediate", 3 },
                { 4, "Cooking", "Creative", "Beginner", 4 },
                { 5, "Gaming", "Leisure", "Advanced", 6 },
                { 6, "Hiking", "Outdoor", "Beginner", 2 }
            });

        migrationBuilder.CreateTable(
            name: "Movies",
            columns: table => new
            {
                MovieId = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(type: "TEXT", nullable: false, maxLength: 150),
                Genre = table.Column<string>(type: "TEXT", nullable: false, maxLength: 50),
                ReleaseYear = table.Column<int>(type: "INTEGER", nullable: false),
                Rating = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Movies", x => x.MovieId));

        migrationBuilder.InsertData(
            table: "Movies",
            columns: new[] { "MovieId", "Title", "Genre", "ReleaseYear", "Rating" },
            values: new object[,]
            {
                { 1, "Interstellar", "Science Fiction", 2014, 10 },
                { 2, "Inception", "Science Fiction", 2010, 9 },
                { 3, "Finding Nemo", "Animation", 2003, 9 },
                { 4, "The Dark Knight", "Action", 2008, 10 },
                { 5, "The Princess Bride", "Adventure", 1987, 8 },
                { 6, "Toy Story", "Animation", 1995, 9 }
            });

        migrationBuilder.CreateTable(
            name: "TeamMembers",
            columns: table => new
            {
                TeamMemberId = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                FullName = table.Column<string>(type: "TEXT", nullable: false, maxLength: 100),
                Birthdate = table.Column<DateTime>(type: "DATETIME", nullable: false),
                CollegeProgram = table.Column<string>(type: "TEXT", nullable: false, maxLength: 100),
                YearInProgram = table.Column<string>(type: "TEXT", nullable: false, maxLength: 30)
            },
            constraints: table => table.PrimaryKey("PK_TeamMembers", x => x.TeamMemberId));

        migrationBuilder.InsertData(
            table: "TeamMembers",
            columns: new[] { "TeamMemberId", "FullName", "Birthdate", "CollegeProgram", "YearInProgram" },
            values: new object[,]
            {
                { 1, "Jordan Ellis", new DateTime(2005, 4, 12), "Computer Information Systems", "Junior" },
                { 2, "Taylor Morgan", new DateTime(2007, 9, 23), "Software Development", "Sophomore" }
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "BreakfastFoods");
        migrationBuilder.DropTable(name: "Hobbies");
        migrationBuilder.DropTable(name: "Movies");
        migrationBuilder.DropTable(name: "TeamMembers");
    }
}
