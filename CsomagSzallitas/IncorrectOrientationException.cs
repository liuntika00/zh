namespace CsomagSzallitas;

public class IncorrectOrientationException : DeliveryException
{
    public Parcel Parcel { get; }

    public IncorrectOrientationException(string message, Parcel parcel)
        : base(message)
    {
        Parcel = parcel;
    }
}
