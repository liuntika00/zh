namespace CsomagSzallitas;

public abstract class Parcel : IDeliverable, IComparable<Parcel>
{
    public int Weight { get; }
    public string Address { get; }
    public Orientation Orientation { get; protected set; }

    protected Parcel(int weight, string address, Orientation orientation)
    {
        Weight = weight;
        Address = address;
        Orientation = orientation;
    }

    protected Parcel(int weight, string address)
        : this(weight, address, Orientation.Arbitrary) { }

    public abstract double CalculatePrice(bool fromLocker);

    public int CompareTo(Parcel? other)
    {
        if (other is null) return 1;
        return Weight.CompareTo(other.Weight);
    }

    public override string ToString()
    {
        return $"Címzett: {Address} / Elhelyezés: {Orientation} / Tömeg:{Weight} g";
    }
}
