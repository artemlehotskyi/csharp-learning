class ExpressParcel : Parcel
{
    public ExpressParcel(double weight) : base(weight)
    {
    }

    public override double GetCost()
    {
        return Weight * 3 + 10;
    }
}
