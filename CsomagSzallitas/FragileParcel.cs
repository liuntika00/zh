namespace CsomagSzallitas;

public class FragileParcel : Parcel
{
    public FragileParcel(int weight, string address, Orientation orientation)
        : base(weight, address, orientation)
    {
        if (orientation == Orientation.Arbitrary)
            throw new IncorrectOrientationException(
                "A törékeny csomag elhelyezési módja nem lehet Arbitrary.", this);
    }

    public override double CalculatePrice(bool fromLocker)
    {
        if (fromLocker)
            throw new DeliveryException("Törékeny csomag nem adható fel automatán keresztül.");

        return 1000 + (Weight * 2);
    }
}
