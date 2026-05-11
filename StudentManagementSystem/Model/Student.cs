using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Model
{
    public class Student : Person, IPrintable
    {
        public string Major { get; set; }
        public List<Course> EnrolledCourses { get; private set; }
        public List<Grade> Grades { get; private set; }

        public Student(int id, string firstName, string lastName, string email, string major)
            : base(id, firstName, lastName, email)
        {
            Major = major;
            EnrolledCourses = new List<Course>();
            Grades = new List<Grade>();
        }

        public void EnrollInCourse(Course course)
        {
            if (!EnrolledCourses.Any(c => c.Id == course.Id))
                EnrolledCourses.Add(course);
        }

        public double GetAverageGrade()
        {
            if (Grades.Count == 0) return 0.0;
            return Grades.Average(g => g.Value);
        }

        public void Print()
        {
            Console.WriteLine($"┌─ STUDENT ────────────────────────────────");
            Console.WriteLine($"│  Name   : {FullName}");
            Console.WriteLine($"│  ID     : {Id}");
            Console.WriteLine($"│  Email  : {Email}");
            Console.WriteLine($"│  Major  : {Major}");

            if (EnrolledCourses.Count > 0)
            {
                Console.WriteLine($"│  Courses: {string.Join(", ", EnrolledCourses.Select(c => c.Name))}");
            }

            if (Grades.Count > 0)
            {
                Console.WriteLine($"│  Grades:");
                foreach (var grade in Grades)
                    Console.WriteLine($"│  {grade}");
                Console.WriteLine($"│  Average: {GetAverageGrade():F2}");
            }
            else
            {
                Console.WriteLine($"│  Grades : None yet");
            }

            Console.WriteLine($"└──────────────────────────────────────────");
        }
    }
}
