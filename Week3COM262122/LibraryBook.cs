using System;
using System.Collections.Generic;
using System.Text;

namespace Week3COM262122
{
    internal class LibraryBook
    {
        public string title;
        public string author;
        public int daysLate;

        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {title}, Author: {author}, Days Late: {daysLate}");
        }
        
        public void CalculateFine()
        {
            double fine = daysLate * 50; 
            Console.WriteLine($"The fine for {title} is ${fine}");
        }
    }
}
