namespace StockFlow.Api.Factories;

public interface IDiscountStrategy
{
    decimal ApplyDiscount(decimal originalTotal);
}

public class RegularDiscount : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal originalTotal) => originalTotal; // Diskon 0%
}

public class VipDiscount : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal originalTotal) => originalTotal * 0.90m; // Diskon 10%
}

public class WholesaleDiscount : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal originalTotal) => originalTotal * 0.80m; // Diskon 20%
}