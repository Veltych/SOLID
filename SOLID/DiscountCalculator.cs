namespace SOLID_Fundamentals //OCP
{
    public interface IDiscountStrategy
    {
        decimal CalculateDiscount(decimal orderAmount);
    }
    public class RegularDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.05m;
    }
    public class PremiumDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.10m;
    }
    public class VipDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.15m;
    }
    public class DiscountCalculator
    {
        private readonly IDiscountStrategy _discountStrategy;
        public DiscountCalculator(IDiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }

        public decimal CalculateDiscount(decimal orderAmount)
        {
            return _discountStrategy.CalculateDiscount(orderAmount);
        }
    }
    public interface IShippingCalculator
    {
        decimal CalculateShipping(decimal weight);
    }
    public class StandartShipping : IShippingCalculator
    {
        public decimal CalculateShipping(decimal weight) => (weight * 0.5m) + 5.00m;
    }
    public class ExpressShipping : IShippingCalculator
    {
        public decimal CalculateShipping(decimal weight) => (weight * 1.0m) + 15.00m;
    }
    public class OvernightShipping : IShippingCalculator
    {
        public decimal CalculateShipping(decimal weight) => (weight * 2.0m) + 25.00m;
    }
    public class IntUSAShipping : IShippingCalculator
    {
        public decimal CalculateShipping(decimal weight) => 30.00m;
    }
    public class IntEURShipping : IShippingCalculator
    {
        public decimal CalculateShipping(decimal weight) => 35.00m;
    }
    public class IntASIAShipping : IShippingCalculator
    {
        public decimal CalculateShipping(decimal weight) => 40.00m;
    }
}
