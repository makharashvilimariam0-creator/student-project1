using System;
using System.Collections.Generic;
using System.Text;

namespace student_project.Moldels
{
    internal class Person(string name)
    {
        public string Name { get; set; } = name;

        public virtual string GetInfo()
        {
            return "Person: " + Name;
        }
    }
}
