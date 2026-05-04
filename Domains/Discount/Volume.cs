namespace Advanced_Billing_System.Domain.Discount
{
    public class Volume : DiscountPolicy
    {
        public decimal Threshold { get; set; }
        public decimal DiscountAmount { get; set; }

        public decimal Apply(decimal amount)
        {
            if (amount >= Threshold)
                return amount - DiscountAmount;

            return amount;
        }
    }
}