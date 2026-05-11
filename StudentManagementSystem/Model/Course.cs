using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Model
{
    public class Course : IPrintable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Credits { get; set; }
        public Teacher? Instructor { get; set; }
        public List<Student> EnrolledStudents { get; private set; }

        public Course(int id, string name, string description, int credits)
        {
            Id = id;
            Name = name;
            Description = description;
            Credits = credits;
            EnrolledStudents = new List<Student>();
        }

        public void AssignInstructor(Teacher teacher)
        {
            Instructor = teacher;
            teacher.AssignCourse(this);
        }

        public void EnrollStudent(Student student)
        {
            if (!EnrolledStudents.Any(s => s.Id == student.Id))
            {
                EnrolledStudents.Add(student);
                student.EnrollInCourse(this);
            }
        }

        public void Print()
        {
            Console.WriteLine($"┌─ COURSE ─────────────────────────────────");
            Console.WriteLine($"│  Name       : {Name}");
            Console.WriteLine($"│  ID         : {Id}");
            Console.WriteLine($"│  Description: {Description}");
            Console.WriteLine($"│  Credits    : {Credits}");
            Console.WriteLine($"│  Instructor : {(Instructor != null ? Instructor.FullName : "TBA")}");

            if (EnrolledStudents.Count > 0)
                Console.WriteLine($"│  Students   : {string.Join(", ", EnrolledStudents.Select(s => s.FullName))}");
            else
                Console.WriteLine($"│  Students   : No students enrolled");

            Console.WriteLine($"└──────────────────────────────────────────");
        }
    }
}
