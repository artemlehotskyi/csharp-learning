abstract class Parcel
{
    public double Weight { get; set; }

    public Parcel(double weight)
    {
        Weight = weight;
    }

    public abstract double GetCost();
}
