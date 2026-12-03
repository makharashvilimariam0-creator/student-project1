using student_project.Extensions;
using student_project.InterFaces;
using student_project.Moldels;


namespace student_project.Services
{
    internal class StudentService : IStudentService
    {
        private const string fileName = "students.json";
        private readonly List<Student> students;
        private readonly JsonFileService<Student> jsonFileService;
        private readonly CourseService courseService = new CourseService();

        public event Action<Student>? StudentAdded;

        public StudentService()
        {
            jsonFileService = new JsonFileService<Student>(fileName);
            students = jsonFileService.GetDataFromFile();

            int maxId = 0;
            foreach (Student s in students)
            {
                if (s.Id > maxId)
                {
                    maxId = s.Id;
                }
            }
            Student.SetNextId(maxId + 1);
        }


        public void CreateStudent(string name, int rollNumber, char grade, int courseId)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty.");
            }
            if (GetByRollNumber(rollNumber) != null)
            {
                throw new ArgumentException("This roll number already exists.");
            }

            Student newStudent = new Student(name.Trim(), rollNumber, char.ToUpper(grade));
            newStudent.CourseId = courseId;
            Create(newStudent);
        }

        public bool UpdateGrade(int rollNumber, char grade)
        {
            Student? student = GetByRollNumber(rollNumber);
            if (student == null)
            {
                return false;
            }
            student.Grade = char.ToUpper(grade);
            jsonFileService.SaveChanges(students);
            return true;
        }


        public void Create(Student newItem)
        {
            students.Add(newItem);
            jsonFileService.SaveChanges(students);
            StudentAdded?.Invoke(newItem); 
        }

        public Student? GetValueById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }

        public IEnumerable<Student> GetAll()
        {
            return students;
        }

        public bool UpdateById(int id, Student item)
        {
            Student? s = GetValueById(id);
            if (s == null)
            {
                return false;
            }
            s.Name = item.Name;
            s.RollNumber = item.RollNumber;
            s.Grade = item.Grade;
            s.CourseId = item.CourseId;
            jsonFileService.SaveChanges(students);
            return true;
        }

        public bool DeleteById(int id)
        {
            Student? s = GetValueById(id);
            if (s == null)
            {
                return false;
            }
            students.Remove(s);
            jsonFileService.SaveChanges(students);
            return true;
        }


        public Student? GetByRollNumber(int rollNumber)
        {
            return students.FirstOrDefault(s => s.RollNumber == rollNumber);
        }

        public List<Student> GetPassingStudents()
        {
            var query = students.Where(s => s.IsPassing);

            return query.ToList();
        }

        public List<Student> GetFailingStudents()
        {
            Predicate<Student> isFailing = delegate (Student s) { return s.Grade == 'F'; };
            return students.FindAll(isFailing);
        }


        public Dictionary<char, int> CountStudentsByGrade()
        {
            Dictionary<char, int> counts = new Dictionary<char, int>();
            char[] grades = { 'A', 'B', 'C', 'D', 'F' };

            foreach (char grade in grades)
            {
                counts[grade] = students.Count(s => s.Grade == grade);
            }
            return counts;
        }

        public double GetAveragePoints()
        {
            if (students.Count == 0)
            {
                return 0;
            }
            return students.Average(s => s.Grade.ToPoints()); 
        }


        public List<Student> GetBestStudents(int count)
        {
            return students.OrderByDescending(s => s.Grade.ToPoints()).Take(count).ToList();
        }

        public List<string> GetStudentCourseReport()
        {
            var query = from student in students
                        join course in courseService.GetAll() on student.CourseId equals course.Id
                        select student.Name + " - " + course.Title + " (teacher: " + course.Teacher.Name + ")";

            return query.ToList();
        }
    }
}
