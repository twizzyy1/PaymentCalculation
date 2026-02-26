using System;
using System.Collections.Generic;

namespace HomeWork2
{
    public class Employee
    {
        public string Name { get; set; }
        public decimal BaseSalary { get; set; }

        public Employee(string name, decimal baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }

        public virtual decimal CalculateMonthlySalary()
        {
            return BaseSalary;
        }

        public virtual string GetEmployeeType()
        {
            return "Сотрудник";
        }
    }

    public class Manager : Employee
    {
        public decimal Bonus { get; set; }

        public Manager(string name, decimal baseSalary, decimal bonus)
            : base(name, baseSalary)
        {
            Bonus = bonus;
        }

        public override decimal CalculateMonthlySalary()
        {
            return BaseSalary + Bonus;
        }

        public override string GetEmployeeType()
        {
            return "Менеджер";
        }
    }

    public class Developer : Employee
    {
        public int LinesOfCodeWritten { get; set; }
        private const decimal RatePerLine = 1.5m;

        public Developer(string name, decimal baseSalary, int linesOfCode)
            : base(name, baseSalary)
        {
            LinesOfCodeWritten = linesOfCode;
        }

        public override decimal CalculateMonthlySalary()
        {
            decimal bonus = LinesOfCodeWritten * RatePerLine;
            return BaseSalary + bonus;
        }

        public override string GetEmployeeType()
        {
            return "Разработчик";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            employees.Add(new Manager("Иван Петров", 100000, 5000));
            employees.Add(new Developer("Анна Сидорова", 90000, 3500));
            employees.Add(new Manager("Олег Васильев", 120000, 10000));
            employees.Add(new Developer("Елена Смирнова", 85000, 4200));

            Console.WriteLine("--- Расчет заработной платы ---\n");

            foreach (var employee in employees)
            {
                decimal salary = employee.CalculateMonthlySalary();
                Console.WriteLine($"Зарплата для {employee.GetEmployeeType()} {employee.Name}: {salary:F0}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}