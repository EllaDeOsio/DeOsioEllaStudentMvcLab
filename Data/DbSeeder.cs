using StudentMvcLab.Models;

namespace StudentMvcLab.Data;

// Seeds the minimum test data for Final Activity #3:
// 3 Departments, 6 Courses, 5 Students, 10 Enrollments.
// Each table is saved in order so IDs come out predictable (Juan Dela Cruz = Student 1).
// Runs only when the Departments table is empty, so your own records are never touched.
public static class DbSeeder
{
    public static void Seed(SchoolDbContext context)
    {
        if (context.Departments.Any()) return;

        var ccis = new Department { Name = "College of Computer and Information Sciences" };
        var ce   = new Department { Name = "College of Engineering" };
        var cba  = new Department { Name = "College of Business Administration" };
        context.Departments.AddRange(ccis, ce, cba);
        context.SaveChanges();

        var adet = new Course { Title = "Application Development and Emerging Technologies (ADET)", Department = ccis };
        var oop  = new Course { Title = "Object-Oriented Programming (OOP)", Department = ccis };
        var dsa  = new Course { Title = "Data Structures and Algorithms", Department = ccis };
        var circ = new Course { Title = "Electrical Circuits", Department = ce };
        var calc = new Course { Title = "Engineering Calculus", Department = ce };
        var acct = new Course { Title = "Principles of Accounting", Department = cba };
        context.Courses.AddRange(adet, oop, dsa, circ, calc, acct);
        context.SaveChanges();

        var s1 = new Student { Name = "Juan Dela Cruz",   Course = "BSCS 3-5", Age = 20 };
        var s2 = new Student { Name = "Maria Santos",     Course = "BSCS 3-5", Age = 21 };
        var s3 = new Student { Name = "Jose Reyes",       Course = "BSECE 2-1", Age = 19 };
        var s4 = new Student { Name = "Ana Bautista",     Course = "BSA 1-2", Age = 18 };
        var s5 = new Student { Name = "Carlo Mendoza",    Course = "BSIT 4-1", Age = 22 };
        context.Students.AddRange(s1, s2, s3, s4, s5);
        context.SaveChanges();

        context.Enrollments.AddRange(
            new Enrollment { Student = s1, Course = adet },
            new Enrollment { Student = s1, Course = oop },
            new Enrollment { Student = s1, Course = dsa },
            new Enrollment { Student = s2, Course = adet },
            new Enrollment { Student = s2, Course = calc },
            new Enrollment { Student = s2, Course = acct },
            new Enrollment { Student = s3, Course = circ },
            new Enrollment { Student = s3, Course = calc },
            new Enrollment { Student = s4, Course = acct },
            new Enrollment { Student = s4, Course = oop }
            // s5 (Carlo Mendoza) intentionally has no enrollments
            // so you can also screenshot the "not enrolled" warning on Details.
        );

        context.SaveChanges();
    }
}
