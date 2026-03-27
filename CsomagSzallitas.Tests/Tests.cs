using NUnit.Framework;
using CsomagSzallitas;

namespace CsomagSzallitas.Tests;

[TestFixture]
public class EnvelopeTests
{
    [Test]
    public void CalculatePrice_FromLocker_ReturnsCorrectPrice()
    {
        var env = new Envelope(750, "Travis Kelce", "Taylor Swift hanglemez");
        double price = env.CalculatePrice(fromLocker: true);
        Assert.That(price, Is.EqualTo(1000));
    }

    [Test]
    public void CalculatePrice_NotFromLocker_ReturnsCorrectPrice()
    {
        var env = new Envelope(30, "John Doe", "Kis levél");
        double price = env.CalculatePrice(fromLocker: false);
        Assert.That(price, Is.EqualTo(200));

        var env2 = new Envelope(300, "Jane Doe", "Közepes csomag");
        double price2 = env2.CalculatePrice(fromLocker: false);
        Assert.That(price2, Is.EqualTo(400));

        var env3 = new Envelope(750, "Travis Kelce", "Taylor Swift hanglemez");
        double price3 = env3.CalculatePrice(fromLocker: false);
        Assert.That(price3, Is.EqualTo(1000));
    }

    [Test]
    public void CalculatePrice_Overweight_ThrowsOverweightException()
    {
        var env = new Envelope(2001, "Heavy Sender", "Nehéz csomag");
        Assert.Throws<OverweightException>(() => env.CalculatePrice(fromLocker: false));
    }
}

[TestFixture]
public class FragileParcelTests
{
    [Test]
    public void CalculatePrice_FromLocker_ThrowsDeliveryException()
    {
        var fp = new FragileParcel(500, "Fragile Receiver", Orientation.Horizontal);
        Assert.Throws<DeliveryException>(() => fp.CalculatePrice(fromLocker: true));
    }

    [Test]
    public void Constructor_ArbitraryOrientation_ThrowsIncorrectOrientationException()
    {
        var ex = Assert.Throws<IncorrectOrientationException>(
            () => new FragileParcel(500, "Fragile Receiver", Orientation.Arbitrary));
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Parcel, Is.Not.Null);
    }
}

[TestFixture]
public class CourierTests
{
    [Test]
    public void PickUpItem_UpdatesTotalWeight()
    {
        var courier = new Courier(5);
        var item1 = new Envelope(300, "Alice", "Levél");
        var item2 = new NormalParcel(500, "Bob");

        courier.PickUpItem(item1);
        courier.PickUpItem(item2);

        Assert.That(courier.TotalWeight, Is.EqualTo(800));
    }

    [Test]
    public void FragilesSorted_ReturnsOnlyFragilesInAscendingOrder()
    {
        var courier = new Courier(5);
        var fp1 = new FragileParcel(800, "Charlie", Orientation.Vertical);
        var fp2 = new FragileParcel(200, "Diana", Orientation.Horizontal);
        var normal = new NormalParcel(500, "Eve");
        var env = new Envelope(100, "Frank", "Levél");

        courier.PickUpItem(fp1);
        courier.PickUpItem(fp2);
        courier.PickUpItem(normal);
        courier.PickUpItem(env);

        var result = courier.FragilesSorted();

        Assert.That(result.Length, Is.EqualTo(2));
        Assert.That(result[0].Weight, Is.EqualTo(200));
        Assert.That(result[1].Weight, Is.EqualTo(800));
    }
}
