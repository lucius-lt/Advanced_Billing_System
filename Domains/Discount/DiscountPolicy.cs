namespace Advanced_Billing_System.Domain.Discount
{
    public interface DiscountPolicy
    {
        decimal Apply(decimal amount);
    }
}