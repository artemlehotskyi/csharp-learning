public class TenPercentDiscount : IPriceRule
{
    public decimal Apply(decimal amount)
    {
        return amount * 0.9m;
    }
}
