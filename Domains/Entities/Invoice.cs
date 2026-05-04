using System;
using Advanced_Billing_System.Domain.E;

namespace Advanced_Billing_System.Domain.Entities
{
    public class Invoice
    {
        public Guid Id { get;  set; }
        public decimal Amount { get;  set; }
        public InvoiceStatus Status { get;  set; }

        private Invoice() { }

        public Invoice(decimal amount)
        {
            Id = Guid.NewGuid();
            Amount = amount;
            Status = InvoiceStatus.Draft;
        }

        public void FinalizeInvoice()
        {
            if (Status != InvoiceStatus.Draft)
                throw new InvalidOperationException("Only Drafts can be finalized.");

            Status = InvoiceStatus.Finalized;
        }

        public void MarkAsPaid()
        {
            if (Status != InvoiceStatus.Finalized)
                throw new InvalidOperationException("Only Finalized can be paid.");

            Status = InvoiceStatus.Paid;
        }

        public void UpdateAmount(decimal newAmount)
        {
            if (Status != InvoiceStatus.Draft)
                throw new InvalidOperationException("Can't modify finalized invoice.");

            Amount = newAmount;
        }
    }
}