string channel = Console.ReadLine()!;
string message = Console.ReadLine()!;

INotifier notifier;

if (channel == "EMAIL")
{
    notifier = new EmailNotifier();
}
else
{
    notifier = new SmsNotifier();
}

Console.WriteLine(notifier.Format(message));
