public class RegularPrice : IPriceRule
{
    public decimal Apply(decimal amount)
    {
        return amount;
    }
}
