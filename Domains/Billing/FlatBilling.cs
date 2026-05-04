namespace Advanced_Billing_System.Domain.Billing
{
    public class FlatBilling : BillingStrategies
    {
        public decimal FlatAmount { get; set; }

        public override decimal Calculate(decimal usage, decimal rate)
            => FlatAmount;
    }
}