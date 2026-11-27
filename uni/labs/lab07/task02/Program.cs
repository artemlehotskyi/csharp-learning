using System;

int count = int.Parse(Console.ReadLine()!);

for (int i = 0; i < count; i++)
{
    string text = Console.ReadLine()!;
    ReadQuantity(text);
}

static void ReadQuantity(string text)
{
    try
    {
        if (text == "failure")
        {
            throw new InvalidOperationException();
        }

        int quantity = int.Parse(text);
        Console.WriteLine($"Quantity: {quantity}");
    }
    catch (FormatException)
    {
        Console.WriteLine("Enter an integer.");
    }
    catch (OverflowException)
    {
        Console.WriteLine("Number is outside the int range.");
    }
    catch (Exception)
    {
        Console.WriteLine("Operation failed.");
    }
}
