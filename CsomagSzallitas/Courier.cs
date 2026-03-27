namespace CsomagSzallitas;

public class Courier
{
    private readonly IDeliverable[] _items;
    private int _count;

    public int TotalWeight { get; private set; }

    public Courier(int capacity)
    {
        _items = new IDeliverable[capacity];
        _count = 0;
        TotalWeight = 0;
    }

    public void PickUpItem(IDeliverable item)
    {
        if (_count >= _items.Length)
            throw new DeliveryException("Nincs több szabad hely a futárnál.");

        _items[_count++] = item;
        TotalWeight += item.Weight;
    }

    public IDeliverable[] FragilesSorted()
    {
        var fragiles = new List<FragileParcel>();
        for (int i = 0; i < _count; i++)
        {
            if (_items[i] is FragileParcel fp)
                fragiles.Add(fp);
        }
        fragiles.Sort();
        return fragiles.ToArray();
    }
}
