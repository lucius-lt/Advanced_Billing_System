using System.Collections.Generic;
using System.Linq;

namespace Advanced_Billing_System.Domain.Billing
{
    public class TierBilling : BillingStrategies
    {
        public List<Tier> Tiers { get; set; } = new();

        public override decimal Calculate(decimal usage, decimal rate)
        {
            decimal total = 0;
            decimal remaining = usage;

            foreach (var tier in Tiers.OrderBy(t => t.UpTo))
            {
                var applicable = System.Math.Min(remaining, tier.UpTo);
                total += applicable * tier.Rate;
                remaining -= applicable;

                if (remaining <= 0) break;
            }

            return total;
        }
    }
}