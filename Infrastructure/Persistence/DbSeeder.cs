using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using workshop_csharp.Domain.Entities;

namespace workshop_csharp.Infrastructure.Persistence;

/// <summary>
/// Seeds the database with sample data for the workshop.
/// Idempotent — running it multiple times will not create duplicates.
/// </summary>
public class DbSeeder(
    WorkshopDbContext db,
    PasswordHasher<User> passwordHasher,
    IConfiguration configuration)
{
    public async Task SeedAsync()
    {
        if (await db.Users.AnyAsync())
        {
            Console.WriteLine("Database already seeded. Skipping.");
            return;
        }

        var users = CreateUsers();
        db.Users.AddRange(users);
        await db.SaveChangesAsync();

        var courses = CreateCourses();
        db.Courses.AddRange(courses);
        await db.SaveChangesAsync();

        var teachers = users.Where(u => u.Role == UserRole.Teacher).ToList();
        var classes = CreateClasses(courses, teachers);
        db.Classes.AddRange(classes);
        await db.SaveChangesAsync();

        var students = users.Where(u => u.Role == UserRole.Student).ToList();
        var enrollments = CreateEnrollments(classes, students);
        db.Enrollments.AddRange(enrollments);
        await db.SaveChangesAsync();
    }

    private List<User> CreateUsers()
    {
        var adminEmail = configuration["AdminUser:Email"] ?? "admin@workshop.local";
        var adminPassword = configuration["AdminUser:Password"] ?? "Admin123!";
        var adminName = configuration["AdminUser:Name"] ?? "Workshop Administrator";

        var users = new List<User>();
        var dummyUser = new User();

        // Administrator (from config)
        var admin = new User
        {
            Name = adminName,
            Email = adminEmail,
            Role = UserRole.Administrator,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        admin.PasswordHash = passwordHasher.HashPassword(dummyUser, adminPassword);
        users.Add(admin);

        // Manager
        var manager = new User
        {
            Name = "Maria Manager",
            Email = "maria@workshop.local",
            Role = UserRole.Manager,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        manager.PasswordHash = passwordHasher.HashPassword(dummyUser, "Manager123!");
        users.Add(manager);

        // Teachers
        var teacher1 = new User
        {
            Name = "Prof. Smith",
            Email = "smith@workshop.local",
            Role = UserRole.Teacher,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        teacher1.PasswordHash = passwordHasher.HashPassword(dummyUser, "Teacher123!");
        users.Add(teacher1);

        var teacher2 = new User
        {
            Name = "Prof. Johnson",
            Email = "johnson@workshop.local",
            Role = UserRole.Teacher,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        teacher2.PasswordHash = passwordHasher.HashPassword(dummyUser, "Teacher123!");
        users.Add(teacher2);

        // Students
        var student1 = new User
        {
            Name = "Alice Johnson",
            Email = "alice@workshop.local",
            Role = UserRole.Student,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        student1.PasswordHash = passwordHasher.HashPassword(dummyUser, "Student123!");
        users.Add(student1);

        var student2 = new User
        {
            Name = "Bob Williams",
            Email = "bob@workshop.local",
            Role = UserRole.Student,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        student2.PasswordHash = passwordHasher.HashPassword(dummyUser, "Student123!");
        users.Add(student2);

        return users;
    }

    private static List<Course> CreateCourses()
    {
        return
        [
            new Course
            {
                Name = "Introduction to Programming",
                Description = "Learn the basics of programming using C#. Covers variables, control flow, functions, and object-oriented principles.",
                DurationHours = 40,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Course
            {
                Name = "Web Development Fundamentals",
                Description = "Build modern web applications with HTML, CSS, JavaScript, and ASP.NET Core.",
                DurationHours = 60,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Course
            {
                Name = "Database Design",
                Description = "Master relational database design, SQL queries, and Entity Framework Core.",
                DurationHours = 30,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        ];
    }

    private static List<Class> CreateClasses(List<Course> courses, List<User> teachers)
    {
        var intro = courses[0];
        var web = courses[1];
        var dbDesign = courses[2];
        var smith = teachers[0];
        var johnson = teachers[1];

        return
        [
            new Class
            {
                Course = intro,
                Teacher = smith,
                Name = "Intro to Programming - Morning Section",
                Schedule = "Mon/Wed 9:00-10:30",
                Location = "Room 101",
                MaxCapacity = 30,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Class
            {
                Course = intro,
                Teacher = johnson,
                Name = "Intro to Programming - Afternoon Section",
                Schedule = "Tue/Thu 14:00-15:30",
                Location = "Room 102",
                MaxCapacity = 25,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Class
            {
                Course = web,
                Teacher = smith,
                Name = "Web Dev - Morning Section",
                Schedule = "Mon/Wed 11:00-12:30",
                Location = "Lab A",
                MaxCapacity = 20,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Class
            {
                Course = web,
                Teacher = smith,
                Name = "Web Dev - Evening Section",
                Schedule = "Tue/Thu 18:00-19:30",
                Location = "Lab B",
                MaxCapacity = 20,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Class
            {
                Course = dbDesign,
                Teacher = johnson,
                Name = "Database Design - Single Section",
                Schedule = "Fri 10:00-13:00",
                Location = "Room 201",
                MaxCapacity = 3,  // Low capacity for edge case testing
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        ];
    }

    private static List<Enrollment> CreateEnrollments(List<Class> classes, List<User> students)
    {
        var alice = students[0];
        var bob = students[1];

        return
        [
            // Alice: enrolled in 3 classes
            new Enrollment { Class = classes[0], Student = alice, EnrolledAt = DateTime.UtcNow },
            new Enrollment { Class = classes[2], Student = alice, EnrolledAt = DateTime.UtcNow },
            new Enrollment { Class = classes[4], Student = alice, EnrolledAt = DateTime.UtcNow },
            // Bob: enrolled in 3 classes (including the near-capacity class)
            new Enrollment { Class = classes[1], Student = bob, EnrolledAt = DateTime.UtcNow },
            new Enrollment { Class = classes[3], Student = bob, EnrolledAt = DateTime.UtcNow },
            new Enrollment { Class = classes[4], Student = bob, EnrolledAt = DateTime.UtcNow }
        ];
    }
}
