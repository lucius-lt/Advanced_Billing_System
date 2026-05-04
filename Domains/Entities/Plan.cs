using System;

namespace Advanced_Billing_System.Domain.Entities
{
    public class Plan
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal BaseRate { get; set; }
    }
}