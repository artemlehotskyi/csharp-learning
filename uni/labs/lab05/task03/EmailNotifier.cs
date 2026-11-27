class EmailNotifier : INotifier
{
    public string Format(string message)
    {
        return "EMAIL: " + message;
    }
}
