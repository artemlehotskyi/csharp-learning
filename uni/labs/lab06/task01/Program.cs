Inventory inventory = new Inventory();

int n = int.Parse(Console.ReadLine()!);

for (int i = 0; i < n; i++)
{
    string[] parts = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    inventory.Add(parts[0], int.Parse(parts[1]));
}

int m = int.Parse(Console.ReadLine()!);

for (int i = 0; i < m; i++)
{
    string[] parts = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    if (inventory.Remove(parts[0], int.Parse(parts[1])))
    {
        Console.WriteLine("OK");
    }
    else
    {
        Console.WriteLine("FAIL");
    }
}

string name = Console.ReadLine()!;

Console.WriteLine(inventory.GetQuantity(name));
Console.WriteLine(inventory.ProductCount);
