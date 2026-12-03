using System;
using System.Collections.Generic;
using System.Text;

namespace student_project.Moldels
{
    internal class Course(string title, int credits, Teacher teacher)
    {
        private static int id = 1; 

        public int Id { get; set; } = id++;
        public string Title { get; set; } = title;
        public int Credits { get; set; } = credits;
        public Teacher Teacher { get; set; } = teacher;
    }
}
