using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeAggregationReport
{
    class Program
    {
        static void Main(string[] args)
        {
            var employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Parth", Department = "IT", Salary = 20000, Age = 21 },
                new Employee { Id = 2, Name = "Ajay", Department = "Finance", Salary = 10000, Age = 30 },
                new Employee { Id = 3, Name = "Ram", Department = "Finance", Salary = 60000, Age = 33 },
                new Employee { Id = 4, Name = "Maria", Department = "HR", Salary = 35000, Age = 22 },
                new Employee { Id = 5, Name = "Sakshi", Department = "IT", Salary = 110000, Age = 45 },
                new Employee { Id = 6, Name = "Ishan", Department = "Finance", Salary = 90000, Age = 50 },
                new Employee { Id = 7, Name = "Alice", Department = "HR", Salary = 70000, Age = 29 },
                new Employee { Id = 8, Name = "Arya", Department = "IT", Salary = 55000, Age = 33 },
                new Employee { Id = 9, Name = "Bob", Department = "Finance", Salary = 40000, Age = 27 },
                new Employee { Id = 10, Name = "Harry", Department = "HR", Salary = 45000, Age = 31 }
            };

            // 1. Total number of employees
            int totalEmployees = employees.Count();

            // 2. Total salary payout
            decimal totalSalary = employees.Sum(e => e.Salary);

            // 3. Average salary
            decimal averageSalary = employees.Average(e => e.Salary);

            // 4. Youngest employee age
            int youngestAge = employees.Min(e => e.Age);

            // 5. Oldest employee age
            int oldestAge = employees.Max(e => e.Age);

            Console.WriteLine($"Total Employees: {totalEmployees}");
            Console.WriteLine($"Total Salary Payout: {totalSalary:N0}");
            Console.WriteLine($"Average Salary: {averageSalary:N0}");
            Console.WriteLine($"Youngest Employee Age: {youngestAge}");
            Console.WriteLine($"Oldest Employee Age: {oldestAge}");
            Console.WriteLine();
            Console.WriteLine("Department-wise Summary:");
            Console.WriteLine();

            // 6. Group by Department and show aggregations
            var deptSummary = employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count(),
                    AvgSalary = g.Average(e => e.Salary),
                    MinSalary = g.Min(e => e.Salary),
                    MaxSalary = g.Max(e => e.Salary)
                });

            foreach (var dept in deptSummary)
            {
                Console.WriteLine($"{dept.Department} \t-> Count: {dept.Count}, Avg Salary: {dept.AvgSalary:N0}, Min: {dept.MinSalary:N0}, Max: {dept.MaxSalary:N0}");
            }

            Console.ReadKey();
        }
    }
}
