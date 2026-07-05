namespace HomeWorckEmployeeManagement
{
    public class Employee
    {
        private string _name;
        private decimal _salary;
        
        public Employee(string name, decimal salary)
        {
            _name = name;
            TrySetSalary(salary);
        }

        public bool AddBonus(decimal bonus)
        {
            if (bonus < 0)
            {
                return false;
            }

            _salary = _salary + bonus;
            return true;
        }

        private bool TrySetSalary(decimal newSalary)
        {
            if (newSalary < 0)
            {
                return false;
            }

            _salary = newSalary;
            return true;
        }

        public string GetName()
        {
            return _name;
        }

        public decimal GetSalary()
        {
            return _salary;
        }
    }
}