namespace Advanced_Billing_System.Domain.Discount
{
    public class SeasonalDiscount : DiscountPolicy
    {
        public decimal Percentage { get; set; }

        public decimal Apply(decimal amount)
            => amount - (amount * Percentage / 100);
    }
}