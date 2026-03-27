namespace CsomagSzallitas;

public class Envelope : IDeliverable
{
    public string Description { get; }
    public int Weight { get; }
    public string Address { get; }

    public Envelope(int weight, string address, string description)
    {
        Weight = weight;
        Address = address;
        Description = description;
    }

    public double CalculatePrice(bool fromLocker)
    {
        if (Weight > 2000)
            throw new OverweightException($"A küldemény tömege ({Weight} g) meghaladja a 2000 grammot.");

        if (Weight <= 50)
            return 200;
        if (Weight <= 500)
            return 400;
        return 1000;
    }

    public override string ToString()
    {
        return $"Címzett: {Address} / Leírás: {Description} / Tömeg:{Weight} g";
    }
}
