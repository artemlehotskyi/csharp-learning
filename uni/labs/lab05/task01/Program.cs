using System.Globalization;

string type = Console.ReadLine()!;
string name = Console.ReadLine()!;
double salary = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);


Employee employee;

if (type == "MANAGER")
{
    double bonus = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

    employee = new Manager(name, salary, bonus);
}
else
{
    employee = new Employee(name, salary);
}

Console.WriteLine(
    employee.GetPay().ToString(CultureInfo.InvariantCulture)
);

