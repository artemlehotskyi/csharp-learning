using System.Globalization;

int n = int.Parse(Console.ReadLine()!);

Parcel[] parcels = new Parcel[n];

for (int i = 0; i < n; i++)
{
    string type = Console.ReadLine()!;
    double weight = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

    if (type == "EXPRESS")
    {
        parcels[i] = new ExpressParcel(weight);
    }
    else
    {
        parcels[i] = new StandardParcel(weight);
    }
}

double min = parcels[0].GetCost();

foreach (Parcel parcel in parcels)
{
    double cost = parcel.GetCost();

    Console.WriteLine(cost.ToString(CultureInfo.InvariantCulture));

    if (cost < min)
    {
        min = cost;
    }
}

Console.WriteLine(min.ToString(CultureInfo.InvariantCulture));
