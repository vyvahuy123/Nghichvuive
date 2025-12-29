namespace BE.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Description { get; set; }
        public string? Sku { get; set; }

        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        public decimal Price { get; set; }
        public decimal? CostPrice { get; set; }

        public int StockQuantity { get; set; }
        public int MinStockLevel { get; set; }

        public string? ImageUrl { get; set; }
        public string Status { get; set; } = "active";

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Category Category { get; set; } = null!;
        public Supplier Supplier { get; set; } = null!;
        public ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
    }
}
