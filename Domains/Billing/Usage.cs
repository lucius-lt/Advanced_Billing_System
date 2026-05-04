namespace Advanced_Billing_System.Domain.Billing
{
    public class Usage : BillingStrategies
    {
        public override decimal Calculate(decimal usage, decimal rate)
            => usage * rate;
    }
}