using System;
using System.Collections.Generic;
using System.Text;

namespace student_project.Extensions
{
    internal static class Extensions
    {
        public static int ToPoints(this char grade)
        {
            switch (grade)
            {
                case 'A': return 4;
                case 'B': return 3;
                case 'C': return 2;
                case 'D': return 1;
                default: return 0;
            }
        }
    }
}
