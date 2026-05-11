using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Model;

namespace StudentManagementSystem.Services
{
    public class CourseService
    {
        private readonly List<Course> _courses = new();
        private int _nextId = 1;

        public Course CreateCourse(string name, string description, int credits)
        {
            var course = new Course(_nextId++, name, description, credits);
            _courses.Add(course);
            return course;
        }

        public Course GetById(int id)
        {
            var course = _courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
                throw new CourseNotFoundException(id);
            return course;
        }

        public List<Course> GetAll() => new List<Course>(_courses);

        public void EnrollStudentInCourse(Student student, Course course)
        {
            course.EnrollStudent(student);
        }

        public void AssignInstructor(Course course, Teacher teacher)
        {
            course.AssignInstructor(teacher);
        }
    }
}
