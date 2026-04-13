namespace LegacyRenewalApp
{
    public interface IDiscountCalculator
    {
        decimal CalculateDiscount(
            Customer customer,
            SubscriptionPlan plan,
            decimal baseAmount,
            int seatCount,
            bool useLoyaltyPoints,
            out string notes);
    }
}