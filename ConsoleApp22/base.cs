public class Employee
{
    public virtual string CalculateBonus()
    {
        return "Employee bonus: $0";
    }
    public class Manager : Employee
    {
        public override string CalculateBonus()
        {
            return "Manager bonus: $1000";
        }
    }
    public class Developer : Employee
    {
        public override string CalculateBonus()
        {
            return "Developer bonus: $500";
        }
    }
}
