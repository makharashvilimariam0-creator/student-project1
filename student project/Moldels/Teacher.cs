using System;
using System.Collections.Generic;
using System.Text;

namespace student_project.Moldels
{
    internal class Teacher(string name, string subject) : Person(name)
    {
        public string Subject { get; set; } = subject;

        public override string GetInfo()
        {
            return "Teacher: " + Name + " (" + Subject + ")";
        }
    }
}
