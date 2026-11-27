public interface IPriceRule
{
    decimal Apply(decimal amount);
}
