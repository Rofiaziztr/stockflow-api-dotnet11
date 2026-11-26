using NUnit.Framework;
using StockFlow.Api.Factories;

namespace StockFlow.Tests.Factories;

[TestFixture]
public class DiscountFactoryTests
{
    private DiscountFactory _factory = null!;

    [SetUp]
    public void Setup()
    {
        _factory = new DiscountFactory();
    }

    [Test]
    public void GetStrategy_VipCustomer_Applies10PercentDiscount()
    {
        var strategy = _factory.GetStrategy("VIP");
        var result = strategy.ApplyDiscount(100_000m);

        Assert.That(result, Is.EqualTo(90_000m));
    }

    [Test]
    public void GetStrategy_WholesaleCustomer_Applies20PercentDiscount()
    {
        var strategy = _factory.GetStrategy("Wholesale");
        var result = strategy.ApplyDiscount(100_000m);

        Assert.That(result, Is.EqualTo(80_000m));
    }

    [Test]
    public void GetStrategy_InvalidCustomerType_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _factory.GetStrategy("UnknownType"));
    }
}