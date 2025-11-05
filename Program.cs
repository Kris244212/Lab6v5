using System;
using System.Collections.Generic;
using System.Linq;
using lab6_v5;

namespace lab6_v5
{
    public delegate bool EmployeeFilter(Employee emp);

    internal class Program
    {
        static void Main()
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee("Олег", 25, 18000),
                new Employee("Марія", 31, 23000),
                new Employee("Іван", 28, 20000),
                new Employee("Юлія", 24, 17000),
                new Employee("Богдан", 35, 25000)
            };

            // Використання делегата з анонімним методом
            EmployeeFilter highSalary = delegate (Employee e)
            {
                return e.Salary > 20000;
            };

            Console.WriteLine("Працівники з зарплатою понад 20000 грн (анонімний метод):");
            DisplayEmployees(employees, highSalary);

            // Використання лямбда-виразу
            Console.WriteLine("\nПрацівники молодші за 30 років (лямбда-вираз):");
            DisplayEmployees(employees, e => e.Age < 30);

            // Використання LINQ (для краси)
            Console.WriteLine("\nПрацівники, відсортовані за зарплатою:");
            var sorted = employees.OrderBy(e => e.Salary);
            foreach (var e in sorted)
                Console.WriteLine(e);
        }

        static void DisplayEmployees(List<Employee> list, EmployeeFilter filter)
        {
            foreach (var emp in list)
            {
                if (filter(emp))
                    Console.WriteLine(emp);
            }
        }
    }
}
