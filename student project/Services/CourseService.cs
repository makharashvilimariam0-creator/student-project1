using student_project.InterFaces;
using student_project.Moldels;

namespace student_project.Services
{
    internal class CourseService : ICrudService<Course>
    {
        private const string fileName = "courses.json";
        private readonly List<Course> courses;
        private readonly JsonFileService<Course> jsonFileService;

        public CourseService()
        {
            jsonFileService = new JsonFileService<Course>(fileName);
            courses = jsonFileService.GetDataFromFile();

            if (courses.Count == 0)
            {
                Create(new Course("Math", 5, new Teacher("Nino Beridze", "Mathematics")));
                Create(new Course("Literature", 3, new Teacher("Giorgi Kapanadze", "Literature")));
                Create(new Course("History", 3, new Teacher("Ana Lomidze", "History")));
                Create(new Course("Programming", 6, new Teacher("Luka Gelashvili", "IT")));
            }
        }

        public void Create(Course newItem)
        {
            courses.Add(newItem);
            jsonFileService.SaveChanges(courses);
        }

        public Course? GetValueById(int id)
        {
            return courses.FirstOrDefault(c => c.Id == id);
        }

        public IEnumerable<Course> GetAll()
        {
            return courses;
        }

        public bool UpdateById(int id, Course item)
        {
            Course? c = GetValueById(id);
            if (c == null)
            {
                return false;
            }
            c.Title = item.Title;
            c.Credits = item.Credits;
            c.Teacher = item.Teacher;
            jsonFileService.SaveChanges(courses);
            return true;
        }

        public bool DeleteById(int id)
        {
            Course? c = GetValueById(id);
            if (c == null)
            {
                return false;
            }
            courses.Remove(c);
            jsonFileService.SaveChanges(courses);
            return true;
        }
    }
}
