public class DiscountPrice : IPriceRule
{
    public decimal Apply(decimal amount)
    {
        return amount * 0.8m;
    }
}
