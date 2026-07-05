using System;

namespace HomeWorckEncapsulation
{
    internal class Program
    {
        static void Main()
        {
            Employee employee = new Employee("Иван Петров", "Разработчик", 80000);

            Console.WriteLine(employee.GetName());
            Console.WriteLine(employee.GetPosition());
            Console.WriteLine(employee.GetInfo());

            decimal currentSalary = employee.GetSalary();
            Console.WriteLine($"Текущая зарплата: {currentSalary} руб.");
            Console.WriteLine(employee.AddBonus(15000));
            Console.WriteLine(employee.AddBonus(-5000));
            Console.WriteLine(employee.Promote("Старший разработчик", 120000));
            Console.WriteLine(employee.SetSalary(-100));
            Console.WriteLine(employee.GetInfo());
        }
    }
	
    public class Employee
    {
        private string _name;
        private decimal _salary;
        private string _position;

        public string GetName()
        {
            return _name;
        }

        public string GetPosition()
        {
            return _position;
        }

        public decimal GetSalary()
        {
            return _salary;
        }

        public Employee(string name, string position, decimal salary)
        {
            _name = name;
            _position = position;
            SetSalary(salary);
        }

        public string SetSalary(decimal newSalary)
        {
            string message;
			
            if (newSalary < 0)
            {
                message = "Ошибка: зарплата не может быть отрицательной";
                return message;
            }
			
            _salary = newSalary;
            message = $"Зарплата установлена: {_salary} руб.";
            return message;
        }

        public string AddBonus(decimal bonus)
        {
            string message;
			
            if (bonus < 0)
            {
                message = "Ошибка: премия не может быть отрицательной";
                return message;
            }
			
            _salary = _salary + bonus;
            message = $"Начислена премия {bonus} руб. Новая зарплата: {_salary} руб.";
            return message;
        }

        public string Promote(string newPosition, decimal newSalary)
        {
            string oldPosition = _position;
            _position = newPosition;
            string salaryResult = SetSalary(newSalary);
            string message = $"{_name} повышен: {oldPosition} -> {_position}. {salaryResult}";
            return message;
        }

        public string GetInfo()
        {
            string message = $"Сотрудник: { _name}, Должность: { _position}, Зарплата: { _salary} руб.";
            return message;
        }
    }
}