using System;
using Advanced_Billing_System.Domain.Billing;

namespace Advanced_Billing_System.Domain.Entities
{
    public class Subscription
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }

        public Plan Plan { get; set; }
        public BillingStrategies BillingStrategies { get; set; }
    }
}