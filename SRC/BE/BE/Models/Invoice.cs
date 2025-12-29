namespace BE.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public string InvoiceCode { get; set; } = null!;
        public int UserId { get; set; }

        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }

        public string? PaymentMethod { get; set; }
        public string PaymentStatus { get; set; } = "unpaid";
        public string OrderStatus { get; set; } = "pending";

        public string? ShippingName { get; set; }
        public string? ShippingPhone { get; set; }
        public string? ShippingAddress { get; set; }

        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public User User { get; set; } = null!;
        public ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
    }
}
