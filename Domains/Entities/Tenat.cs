using System;
using System.Collections.Generic;

namespace Advanced_Billing_System.Domain.Entities
{
    public class Tenant
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public List<Subscription> Subscriptions { get; set; } = new();
    }
}