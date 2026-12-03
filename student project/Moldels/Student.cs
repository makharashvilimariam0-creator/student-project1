using System.Text.Json.Serialization;

namespace student_project.Moldels
{
    internal class Student(string name, int rollNumber, char grade) : Person(name)
    {
        private static int id = 1;

        public int Id { get; set; } = id++;
        public int RollNumber { get; set; } = rollNumber;
        public char Grade { get; set; } = grade;

        public int CourseId { get; set; }

  
        public List<int> SubjectIds { get; set; } = new List<int>();

        [JsonIgnore]
        public bool IsPassing
        {
            get { return Grade != 'F'; }
        }

        public static void SetNextId(int nextId)
        {
            id = nextId;
        }

        public void AssignToCourse(int courseId)
        {
            CourseId = courseId;
        }

        public bool AddSubject(int subjectId)
        {
            if (SubjectIds.Contains(subjectId))
            {
                return false;
            }
            SubjectIds.Add(subjectId);
            return true;
        }

        public bool RemoveSubject(int subjectId)
        {
            return SubjectIds.Remove(subjectId);
        }

        public bool IsEnrolledIn(int subjectId)
        {
            return SubjectIds.Contains(subjectId);
        }

        public override string GetInfo()
        {
            return "Student: " + Name + ", roll number " + RollNumber;
        }

        public override string ToString()
        {
            return $"{RollNumber,-6}{Name,-18}{Grade,-7}";
        }
    }
}

