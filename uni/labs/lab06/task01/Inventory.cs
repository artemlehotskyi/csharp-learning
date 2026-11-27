class Inventory
{
    private Dictionary<string, int> products = new Dictionary<string, int>();

    public int ProductCount
    {
        get { return products.Count; }
    }

    public void Add(string name, int quantity)
    {
        if (quantity <= 0)
        {
            return;
        }

        if (products.TryGetValue(name, out int current))
        {
            products[name] = current + quantity;
        }
        else
        {
            products[name] = quantity;
        }
    }

    public bool Remove(string name, int quantity)
    {
        if (quantity < 0)
        {
            return false;
        }

        if (!products.TryGetValue(name, out int current))
        {
            return false;
        }

        if (current < quantity)
        {
            return false;
        }

        if (current == quantity)
        {
            products.Remove(name);
        }
        else
        {
            products[name] = current - quantity;
        }

        return true;
    }

    public int GetQuantity(string name)
    {
        if (products.TryGetValue(name, out int quantity))
        {
            return quantity;
        }

        return 0;
    }
}
