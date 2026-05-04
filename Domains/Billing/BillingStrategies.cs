namespace Advanced_Billing_System.Domain.Billing
{
    public abstract class BillingStrategies
    {
        public abstract decimal Calculate(decimal usage, decimal rate);
    }
}