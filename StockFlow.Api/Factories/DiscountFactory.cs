namespace StockFlow.Api.Factories;

public interface IDiscountFactory
{
    IDiscountStrategy GetStrategy(string customerType);
}

public class DiscountFactory : IDiscountFactory
{
    public IDiscountStrategy GetStrategy(string customerType)
    {
        return customerType.Trim().ToLowerInvariant() switch
        {
            "vip" => new VipDiscount(),
            "wholesale" => new WholesaleDiscount(),
            "regular" or "" => new RegularDiscount(),
            _ => throw new ArgumentException($"Tipe pelanggan '{customerType}' tidak valid. Gunakan: Regular, VIP, atau Wholesale.")
        };
    }
}