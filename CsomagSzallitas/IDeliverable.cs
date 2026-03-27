namespace CsomagSzallitas;

public interface IDeliverable
{
    int Weight { get; }
    string Address { get; }
    double CalculatePrice(bool fromLocker);
}
