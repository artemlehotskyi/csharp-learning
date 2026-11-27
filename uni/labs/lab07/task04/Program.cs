using System;
using System.Globalization;

int count = int.Parse(Console.ReadLine()!);

for (int i = 0; i < count; i++)
{
    string[] parts = Console.ReadLine()!.Split(' ');
    decimal amount = decimal.Parse(parts[0], CultureInfo.InvariantCulture);
    string ruleName = parts[1];

    IPriceRule rule;

    if (ruleName == "regular")
    {
        rule = new RegularPrice();
    }
    else if (ruleName == "discount")
    {
        rule = new DiscountPrice();
    }
    else if (ruleName == "ten")
    {
        rule = new TenPercentDiscount();
    }
    else
    {
        throw new ArgumentException("Unknown price rule.");
    }

    decimal price = CalculatePrice(amount, rule);
    Console.WriteLine(price.ToString("0.##", CultureInfo.InvariantCulture));
}

static decimal CalculatePrice(decimal amount, IPriceRule rule)
{
    return rule.Apply(amount);
}
