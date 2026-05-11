using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Services;

//  Student Management System

var studentService = new StudentService();
var courseService  = new CourseService();
var gradingService = new GradingService();

// Create Teachers 
Console.WriteLine("\n1. CREATING TEACHERS");

var drSmith  = new StudentManagementSystem.Model.Teacher(1, "Alice",  "Smith",  "a.smith@uni.edu",  "Computer Science");
var drPatel  = new StudentManagementSystem.Model.Teacher(2, "Rohan",  "Patel",  "r.patel@uni.edu",  "Mathematics");
var drLopez  = new StudentManagementSystem.Model.Teacher(3, "Elena",  "Lopez",  "e.lopez@uni.edu",  "Physics");

drSmith.Print();
drPatel.Print();
drLopez.Print();

// Create Courses 
Console.WriteLine("\n2. CREATING COURSES");

var cs101   = courseService.CreateCourse("Intro to Programming",    "Fundamentals of CS and C#",         3);
var math201 = courseService.CreateCourse("Calculus II",             "Integration techniques and series",  4);
var phys101 = courseService.CreateCourse("Physics I",               "Classical mechanics and kinematics", 4);
var cs201   = courseService.CreateCourse("Data Structures",         "Lists, trees, graphs, algorithms",   3);

courseService.AssignInstructor(cs101,   drSmith);
courseService.AssignInstructor(math201, drPatel);
courseService.AssignInstructor(phys101, drLopez);
courseService.AssignInstructor(cs201,   drSmith);

foreach (var c in courseService.GetAll()) c.Print();

// Create Students 
Console.WriteLine("\n3. ENROLLING STUDENTS");

var dachi   = studentService.CreateStudent("Dachi",   "Beridze",  "d.beridze@uni.edu", "Computer Science");
var luka    = studentService.CreateStudent("Luka",    "Giorgi",   "l.giorgi@uni.edu",  "Computer Science");
var nino    = studentService.CreateStudent("Nino",    "Tskhvediani", "n.tsk@uni.edu",  "Mathematics");
var giorgi  = studentService.CreateStudent("Giorgi",  "Maisuradze","g.mais@uni.edu",   "Physics");

// Enroll students in courses
courseService.EnrollStudentInCourse(dachi,  cs101);
courseService.EnrollStudentInCourse(dachi,  math201);
courseService.EnrollStudentInCourse(dachi,  cs201);

courseService.EnrollStudentInCourse(luka,   cs101);
courseService.EnrollStudentInCourse(luka,   cs201);

courseService.EnrollStudentInCourse(nino,   math201);
courseService.EnrollStudentInCourse(nino,   phys101);

courseService.EnrollStudentInCourse(giorgi, phys101);
courseService.EnrollStudentInCourse(giorgi, math201);

Console.WriteLine("Enrollment complete. Students added to courses.\n");

// Assign Grades 
Console.WriteLine("\n4. ASSIGNING GRADES");

gradingService.AddGrade(dachi,  cs101,   92.5);
gradingService.AddGrade(dachi,  math201, 87.0);
gradingService.AddGrade(dachi,  cs201,   95.0);

gradingService.AddGrade(luka,   cs101,   78.0);
gradingService.AddGrade(luka,   cs201,   83.5);

gradingService.AddGrade(nino,   math201, 91.0);
gradingService.AddGrade(nino,   phys101, 88.0);

gradingService.AddGrade(giorgi, phys101, 74.5);
gradingService.AddGrade(giorgi, math201, 69.0);

Console.WriteLine("All grades assigned successfully.\n");

// Print All Students (with grades & averages) 
Console.WriteLine("\n5. STUDENT REPORT");

foreach (var s in studentService.GetAll())
{
    s.Print();
    Console.WriteLine();
}

// Print Course Averages 
Console.WriteLine("\n6. COURSE AVERAGES");

foreach (var course in courseService.GetAll())
{
    double avg = gradingService.GetCourseAverage(course);
    Console.WriteLine($"  {course.Name,-30} → Class avg: {(avg > 0 ? avg.ToString("F2") : "N/A  (no grades yet)")}");
}

// Error Handling 
Console.WriteLine("\n7. ERROR HANDLING ");

// StudentNotFoundException
Console.WriteLine("» Attempting to fetch non-existent student (ID: 999)...");
try
{
    var ghost = studentService.GetById(999);
}
catch (StudentNotFoundException ex)
{
    Console.WriteLine($"  ✗ Caught StudentNotFoundException: {ex.Message}");
}

// CourseNotFoundException
Console.WriteLine("» Attempting to fetch non-existent course (ID: 42)...");
try
{
    var ghost = courseService.GetById(42);
}
catch (CourseNotFoundException ex)
{
    Console.WriteLine($"  ✗ Caught CourseNotFoundException: {ex.Message}");
}

// InvalidGradeException — out-of-range value
Console.WriteLine("» Attempting to assign grade of 150 to Dachi in CS101...");
try
{
    gradingService.AddGrade(dachi, cs101, 150.0);
}
catch (InvalidGradeException ex)
{
    Console.WriteLine($"  ✗ Caught InvalidGradeException: {ex.Message}");
}

// InvalidGradeException — student not enrolled
Console.WriteLine("» Attempting to grade Luka in Physics I (not enrolled)...");
try
{
    gradingService.AddGrade(luka, phys101, 88.0);
}
catch (InvalidGradeException ex)
{
    Console.WriteLine($"  ✗ Caught InvalidGradeException: {ex.Message}");
}

// Final summary 
Console.WriteLine("\n8. SYSTEM SUMMARY");
Console.WriteLine($"  Total students : {studentService.GetAll().Count}");
Console.WriteLine($"  Total courses  : {courseService.GetAll().Count}");
Console.WriteLine($"  Top student    : {studentService.GetAll().OrderByDescending(s => s.GetAverageGrade()).First().FullName} " +
                  $"(avg {studentService.GetAll().Max(s => s.GetAverageGrade()):F2})");
Console.WriteLine();
Console.WriteLine("  All systems operational. Goodbye!");
Console.WriteLine();
