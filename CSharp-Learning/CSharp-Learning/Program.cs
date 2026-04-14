using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharp_Learning
{
    class Employee
    {
        public string Name { get; set; }
        public string Department { get; set; }
        public int Salary { get; set; }
        public int Age { get; set; }
    }

    class Program
    {
        static void Main()
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee { Name="John", Department="IT", Salary=60000, Age=25 },
                new Employee { Name="Alice", Department="HR", Salary=45000, Age=30 },
                new Employee { Name="Mark", Department="IT", Salary=90000, Age=28 },
                new Employee { Name="Sara", Department="HR", Salary=70000, Age=26 }
            };

            Console.WriteLine("High Salary Employees:");
            var highSalary = employees.Where(e => e.Salary > 50000);
            foreach (var e in highSalary)
                Console.WriteLine(e.Name);

            var grouped = employees.GroupBy(e => e.Department);

            foreach (var group in grouped)
            {
                Console.WriteLine($"\nDepartment: {group.Key}");

                Console.WriteLine($"Average Salary: {group.Average(e => e.Salary)}");

                var youngest = group.OrderBy(e => e.Age).First();
                Console.WriteLine($"Youngest: {youngest.Name}");
            }

            bool highPaid = employees.Any(e => e.Salary > 100000);
            Console.WriteLine($"\nEmployees earning > 1 lakh? {highPaid}");
        }
    }
}