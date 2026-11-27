ServiceQueue queue = new ServiceQueue();

int n = int.Parse(Console.ReadLine()!);

for (int i = 0; i < n; i++)
{
    PrintJoin(queue, Console.ReadLine()!);
}

PrintName(queue.Peek());

int k = int.Parse(Console.ReadLine()!);

for (int i = 0; i < k; i++)
{
    PrintName(queue.Serve());
}

PrintJoin(queue, Console.ReadLine()!);

Console.WriteLine(queue.Count);


static void PrintJoin(ServiceQueue queue, string name)
{
    if (queue.Join(name))
    {
        Console.WriteLine("OK");
    }
    else
    {
        Console.WriteLine("DUPLICATE");
    }
}

static void PrintName(string? name)
{
    if (name == null)
    {
        Console.WriteLine("EMPTY");
    }
    else
    {
        Console.WriteLine(name);
    }
}
