class Manager : Employee
{
    public double Bonus { get; set; }
    
    public Manager(string name, double salary, double bonus) : base(name, salary)
    {
        Bonus = bonus;
    }

    public override double GetPay()
    {
        return base.GetPay() + Bonus;
    }
}
