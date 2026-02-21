using System;
using System.Collections.Generic;
using static Employee;

class Program
{
    static void Main()
    {
        List<Employee> employees = new List<Employee>
        {
            new Manager(),
            new Developer()
        };

        foreach (var e in employees)
        {
            Console.WriteLine(e.CalculateBonus());
        }
    }
}