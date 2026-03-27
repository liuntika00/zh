namespace CsomagSzallitas;

public class NormalParcel : Parcel
{
    private static readonly Random _random = new Random();

    public NormalParcel(int weight, string address)
        : base(weight, address)
    {
        Orientation = (Orientation)_random.Next(0, 3);
    }

    public override double CalculatePrice(bool fromLocker)
    {
        double price = 500 + Weight;
        if (fromLocker)
            price -= 250;
        return price;
    }
}
