using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Models;

namespace StudentPortal.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext db, IConfiguration config)
    {
        // Create DB if not exists
        db.Database.EnsureCreated();

        if (db.Users.Any()) return; // Already seeded

        bool vulnerable = config.GetValue<bool>("Vulnerable");

        // Seed admin
        var admin = new User
        {
            Email = "admin@example.com",
            Role = "admin",
            PasswordHash = vulnerable ? "Admin123!" : BCrypt.Net.BCrypt.HashPassword("Admin123!")
        };
        db.Users.Add(admin);

        // Seed two students + accounts
        var aliceUser = new User
        {
            Email = "alice@example.com",
            Role = "student",
            PasswordHash = vulnerable ? "Student123!" : BCrypt.Net.BCrypt.HashPassword("Student123!")
        };
        var bobUser = new User
        {
            Email = "bob@example.com",
            Role = "student",
            PasswordHash = vulnerable ? "Student123!" : BCrypt.Net.BCrypt.HashPassword("Student123!")
        };
        db.Users.AddRange(aliceUser, bobUser);
        db.SaveChanges();

        var alice = new Student { UserId = aliceUser.Id, FirstName = "Alice", LastName = "Anderson", StudentNumber = "S1001" };
        var bob = new Student { UserId = bobUser.Id, FirstName = "Bob", LastName = "Brown", StudentNumber = "S1002" };
        db.Students.AddRange(alice, bob);

        var c1 = new Course { Code = "CST101", Title = "Intro to Computing", Description = "Basics of computing." };
        var c2 = new Course { Code = "WEB201", Title = "Web Development", Description = "HTML/CSS/JS." };
        var c3 = new Course { Code = "DB301", Title = "Databases", Description = "Relational modeling + SQL." };
        db.Courses.AddRange(c1, c2, c3);
        db.SaveChanges();

        db.Enrollments.AddRange(
            new Enrollment { StudentId = alice.Id, CourseId = c2.Id, Grade = "A" },
            new Enrollment { StudentId = alice.Id, CourseId = c3.Id, Grade = "B+" },
            new Enrollment { StudentId = bob.Id, CourseId = c1.Id, Grade = "A-" }
        );

        db.SaveChanges();
    }
}
