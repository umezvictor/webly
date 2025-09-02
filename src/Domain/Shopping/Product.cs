using System.ComponentModel.DataAnnotations;

namespace Domain.Shopping
{
    /// <summary>
    /// product should be abstracted from the order, and user details
    /// </summary>
    public sealed class Product
    {
        [Key]
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; } = null!;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public string Unit { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public List<LineItem> LineItems { get; set; } = new List<LineItem>();


    }
}
