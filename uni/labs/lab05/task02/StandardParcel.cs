class StandardParcel : Parcel
{
    public StandardParcel(double weight) : base(weight)
    {
    }

    public override double GetCost()
    {
        return Weight * 2;
    }
}
