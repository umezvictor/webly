using System.ComponentModel.DataAnnotations;

namespace Domain.Shopping
{
    /// <summary>
    /// each order detail represents a line item in an order
    /// </summary>
    public sealed class LineItem
    {
        [Key]
        public int LineItemId { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }

    }
}
