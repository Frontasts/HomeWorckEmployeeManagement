using System;

namespace HomeWorckEmployeeManagement
{
    internal class Program
    {
        static void Main()
        {
            Employee employee = new Employee("Иван Петров", 80000);

            Console.WriteLine(employee.GetName());

            decimal currentSalary = employee.GetSalary();
            Console.WriteLine($"Текущая зарплата: {currentSalary} руб.");
            Console.WriteLine(employee.AddBonus(15000));
            Console.WriteLine(employee.AddBonus(-5000));
        }
    }
}