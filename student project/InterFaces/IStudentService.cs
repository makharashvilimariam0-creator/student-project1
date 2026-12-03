using student_project.Moldels;
using System;
using System.Collections.Generic;
using System.Text;

namespace student_project.InterFaces
{
    internal interface IStudentService
        : ICrudService<Student>
    {
        
        void CreateStudent(string name, int rollNumber, char grade, int courseId);
        bool UpdateGrade(int rollNumber, char grade);


        Student? GetByRollNumber(int rollNumber);
        List<Student> GetPassingStudents();
        List<Student> GetFailingStudents();

        Dictionary<char, int> CountStudentsByGrade();
        double GetAveragePoints();

        List<Student> GetBestStudents(int count);
        List<string> GetStudentCourseReport();
    }
}
