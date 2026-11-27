using System;

var order = new Order();
int count = int.Parse(Console.ReadLine()!);

for (int i = 0; i < count; i++)
{
    int quantity = int.Parse(Console.ReadLine()!);
    TryPlace(order, quantity);
}

static void TryPlace(Order order, int quantity)
{
    Console.WriteLine($"Quantity: {quantity}");

    try
    {
        order.Place(quantity);
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine(ex.Message);
    }
    finally
    {
        Console.WriteLine("Attempt finished.");
    }
}

class Order
{
    public void Place(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(null, "Quantity must be greater than zero.");
        }

        Console.WriteLine("Order saved.");
    }
}
