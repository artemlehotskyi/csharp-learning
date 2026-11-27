class SmsNotifier : INotifier
{
    public string Format(string message)
    {
        if (message.Length > 20)
        {
            message = message.Substring(0, 20);
        }

        return "SMS: " + message;
    }
}
