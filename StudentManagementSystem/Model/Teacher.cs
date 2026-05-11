using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Model
{
    public class Teacher : Person, IPrintable
    {
        public string Department { get; set; }
        public List<Course> TeachingCourses { get; private set; }

        public Teacher(int id, string firstName, string lastName, string email, string department)
            : base(id, firstName, lastName, email)
        {
            Department = department;
            TeachingCourses = new List<Course>();
        }

        public void AssignCourse(Course course)
        {
            if (!TeachingCourses.Any(c => c.Id == course.Id))
                TeachingCourses.Add(course);
        }

        public void Print()
        {
            Console.WriteLine($"┌─ TEACHER ────────────────────────────────");
            Console.WriteLine($"│  Name      : {FullName}");
            Console.WriteLine($"│  ID        : {Id}");
            Console.WriteLine($"│  Email     : {Email}");
            Console.WriteLine($"│  Department: {Department}");

            if (TeachingCourses.Count > 0)
                Console.WriteLine($"│  Courses   : {string.Join(", ", TeachingCourses.Select(c => c.Name))}");
            else
                Console.WriteLine($"│  Courses   : None assigned");

            Console.WriteLine($"└──────────────────────────────────────────");
        }
    }
}
