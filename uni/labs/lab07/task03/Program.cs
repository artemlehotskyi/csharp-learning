using System;
using System.Collections.Generic;
using System.Globalization;

var prices = new Dictionary<string, decimal>
{
    ["coffee"] = 40m,
    ["tea"] = 25m,
    ["juice"] = 30m
};

string[] shelf = ["coffee", "tea", "juice"];

int count = int.Parse(Console.ReadLine()!);

for (int i = 0; i < count; i++)
{
    string[] parts = Console.ReadLine()!.Split(' ');
    string action = parts[0];

    try
    {
        if (action == "price")
        {
            decimal price = prices[parts[1]];
            Console.WriteLine(price.ToString("0.##", CultureInfo.InvariantCulture));
        }
        else if (action == "shelf")
        {
            int index = int.Parse(parts[1]);
            Console.WriteLine(shelf[index]);
        }
        else if (action == "split")
        {
            decimal total = decimal.Parse(parts[1], CultureInfo.InvariantCulture);
            int people = int.Parse(parts[2]);
            decimal share = total / people;
            Console.WriteLine(share.ToString("0.##", CultureInfo.InvariantCulture));
        }
    }
    catch (KeyNotFoundException)
    {
        Console.WriteLine("Unknown product.");
    }
    catch (IndexOutOfRangeException)
    {
        Console.WriteLine("Index is out of range.");
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("Division by zero.");
    }
}
