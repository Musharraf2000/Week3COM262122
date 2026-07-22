using System;
using System.Collections.Generic;
using System.Text;

namespace Week3COM262122
{
    internal class Student
    {
        public string name;
        public int age;
        public string studentID;

        public string Walk()
        {
            return $"{name} is walking to class.";
        }

        public void Study()
        {
            Console.WriteLine($"{name} is studying for exams.");
        }

    }
}
