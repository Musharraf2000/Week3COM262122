using System;
using System.Collections.Generic;
using System.Text;

namespace Week3COM262122
{
    internal class Cat
    {
        public string name;
        public int age;
        public string furColor;

        public void play()
        {
            Console.WriteLine($"{name} is playing outside");
        }

        public void eat()
        {
            Console.WriteLine($"{name} is eating");
        }

        public void sleep()
        {
            Console.WriteLine($"{name} is sleeping");
        }
    }
}
