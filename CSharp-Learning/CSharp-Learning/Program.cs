using System;
using System.Collections.Generic;

namespace Collections
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, List<int>> students = new Dictionary<string, List<int>>();

            Console.Write("Enter number of students : ");

            int studentCount = int.Parse(Console.ReadLine());

            for(int i = 0; i < studentCount; i++)
            {
                Console.Write($"Enter name of the student {i+1}: ");

                string name = Console.ReadLine();

                Console.Write("Enter number of subjects : ");

                int subjectCount = int.Parse(Console.ReadLine());

                List<int> marks = new List<int>();

                for(int j = 0; j < subjectCount; j++)
                {
                    Console.Write($"Enter marks for subject {j + 1}");
                    int score = int.Parse(Console.ReadLine());
                    marks.Add(score);
                }

            }

            string topperName = "";
            double highestAverage = 0.0;

            Console.WriteLine("=== Average marks ===");

            foreach(var student in students)
            {
                int total = 0;

                foreach(int mark in student.Value)
                {
                    total += mark;
                }

                double average = total / (double)student.Value.Count;

                if (average > highestAverage)
                {
                    highestAverage = average;
                    topperName = student.Key;
                }
            }

            Console.WriteLine($"\n Topper : {topperName}");

            Console.WriteLine("\n Failed Students :");

            foreach(var student in students)
            {
                bool failed = false;

                foreach(int mark in student.Value)
                {
                    if (mark < 40)
                    {
                        failed = true;
                        break;
                    }
                }

                if(failed)
                {
                    Console.WriteLine($"Student {student.Key} failed the exams.");
                }
            }
            
        }
    }
}