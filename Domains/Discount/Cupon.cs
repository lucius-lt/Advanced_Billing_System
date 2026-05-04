namespace Advanced_Billing_System.Domain.Discount
{
    public class Coupon : DiscountPolicy
    {
        public decimal Value { get; set; }

        public decimal Apply(decimal amount)
            => System.Math.Max(0, amount - Value);
    }
}