class ServiceQueue
{
    private Queue<string> queue = new Queue<string>();
    private HashSet<string> waiting = new HashSet<string>();

    public int Count
    {
        get { return queue.Count; }
    }

    public bool Join(string name)
    {
        if (!waiting.Add(name))
        {
            return false;
        }

        queue.Enqueue(name);
        return true;
    }

    public string? Serve()
    {
        if (queue.Count == 0)
        {
            return null;
        }

        string name = queue.Dequeue();
        waiting.Remove(name);
        return name;
    }

    public string? Peek()
    {
        if (queue.Count == 0)
        {
            return null;
        }

        return queue.Peek();
    }
}
