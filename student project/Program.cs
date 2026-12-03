using student_project.Moldels;
using student_project.Services;
StudentService studentService = new StudentService();
CourseService courseService = new CourseService();

studentService.StudentAdded += ShowAddedMessage;

ShowMenu();

bool running = true;
while (running)
{
    Console.WriteLine();
    Console.Write("Your choice: ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddStudent(studentService, courseService);
            break;
        case "2":
            ShowAllStudents(studentService, courseService);
            break;
        case "3":
            SearchStudent(studentService);
            break;
        case "4":
            UpdateGrade(studentService);
            break;
        case "5":
            DeleteStudent(studentService);
            break;
        case "6":
            ShowReports(studentService);
            break;
        case "7":
            ShowCourses(courseService);
            break;
        case "8":
            running = false;
            Console.WriteLine("Goodbye!");
            break;
        default:
            Console.WriteLine("Please choose a number from 1 to 8.");
            break;
    }
}


static void ShowMenu()
{
    Console.WriteLine("Student Management System");
    Console.WriteLine("1. Add new student");
    Console.WriteLine("2. View all students");
    Console.WriteLine("3. Search student by roll number");
    Console.WriteLine("4. Update student grade");
    Console.WriteLine("5. Delete student");
    Console.WriteLine("6. Reports");
    Console.WriteLine("7. Courses and teachers");
    Console.WriteLine("8. Exit");
}


static void ShowAddedMessage(Student student)
{
    Console.WriteLine("Student added: " + student.GetInfo());
}

static void AddStudent(StudentService studentService, CourseService courseService)
{
    try
    {
        Console.Write("Name: ");
        string name = Console.ReadLine() ?? "";

        int rollNumber = ReadNumber("Roll number: ");
        char grade = ReadGrade("Grade (A, B, C, D, F): ");
        int courseId = ChooseCourse(courseService);

        studentService.CreateStudent(name, rollNumber, grade, courseId);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
}

static void ShowAllStudents(StudentService studentService, CourseService courseService)
{
    List<Student> students = studentService.GetAll().ToList();

    if (students.Count == 0)
    {
        Console.WriteLine("No students yet.");
        return;
    }

    Console.WriteLine(string.Format("{0,-6}{1,-18}{2,-7}{3}", "Roll", "Name", "Grade", "Course"));
    Console.WriteLine(new string('-', 45));

    foreach (Student student in students)
    {
        Course? course = courseService.GetValueById(student.CourseId);
        string title = course == null ? "-" : course.Title;
        Console.WriteLine(student.ToString() + title);
    }
}

static void SearchStudent(StudentService studentService)
{
    int rollNumber = ReadNumber("Roll number to search: ");
    Student? student = studentService.GetByRollNumber(rollNumber);

    if (student == null)
    {
        Console.WriteLine("Student not found.");
    }
    else
    {
        Console.WriteLine(student.GetInfo() + ", grade " + student.Grade);
    }
}

static void UpdateGrade(StudentService studentService)
{
    int rollNumber = ReadNumber("Roll number of the student: ");

    if (studentService.GetByRollNumber(rollNumber) == null)
    {
        Console.WriteLine("Student not found.");
        return;
    }

    char grade = ReadGrade("New grade (A, B, C, D, F): ");
    studentService.UpdateGrade(rollNumber, grade);
    Console.WriteLine("Grade updated.");
}

static void DeleteStudent(StudentService studentService)
{
    int rollNumber = ReadNumber("Roll number to delete: ");
    Student? student = studentService.GetByRollNumber(rollNumber);

    if (student == null)
    {
        Console.WriteLine("Student not found.");
        return;
    }

    studentService.DeleteById(student.Id);
    Console.WriteLine("Student deleted.");
}

static void ShowReports(StudentService studentService)
{
    if (studentService.GetAll().Count() == 0)
    {
        Console.WriteLine("No students yet.");
        return;
    }

    Console.WriteLine("Passing students: " + studentService.GetPassingStudents().Count);

    Console.WriteLine("Failing students:");
    foreach (Student student in studentService.GetFailingStudents())
    {
        Console.WriteLine("  " + student.Name);
    }

    Console.WriteLine("Average points: " + Math.Round(studentService.GetAveragePoints(), 2));

    Console.WriteLine("Best 3 students:");
    foreach (Student student in studentService.GetBestStudents(3))
    {
        Console.WriteLine("  " + student.Name + " - " + student.Grade);
    }

    Console.WriteLine("Students per grade:");
    foreach (KeyValuePair<char, int> pair in studentService.CountStudentsByGrade())
    {
        Console.WriteLine("  " + pair.Key + ": " + pair.Value);
    }

    Console.WriteLine("Students and their courses:");
    foreach (string line in studentService.GetStudentCourseReport())
    {
        Console.WriteLine("  " + line);
    }
}

static void ShowCourses(CourseService courseService)
{
    foreach (Course course in courseService.GetAll())
    {
        Console.WriteLine(course.Id + ". " + course.Title + " (" + course.Credits + " credits) - " + course.Teacher.GetInfo());
    }
}


static int ReadNumber(string message)
{
    while (true)
    {
        Console.Write(message);
        if (int.TryParse(Console.ReadLine(), out int number) && number > 0)
        {
            return number;
        }
        Console.WriteLine("Please enter a positive whole number.");
    }
}

static char ReadGrade(string message)
{
    char[] validGrades = { 'A', 'B', 'C', 'D', 'F' };

    while (true)
    {
        Console.Write(message);
        string input = (Console.ReadLine() ?? "").Trim().ToUpper();

        if (input.Length == 1 && validGrades.Contains(input[0]))
        {
            return input[0];
        }
        Console.WriteLine("Grade must be A, B, C, D or F.");
    }
}

static int ChooseCourse(CourseService courseService)
{
    Console.WriteLine("Courses:");
    foreach (Course course in courseService.GetAll())
    {
        Console.WriteLine("  " + course.Id + ". " + course.Title);
    }

    while (true)
    {
        int id = ReadNumber("Course number: ");
        if (courseService.GetValueById(id) != null)
        {
            return id;
        }
        Console.WriteLine("No such course.");
    }
}