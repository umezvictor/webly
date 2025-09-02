using Domain.Users;
using System.ComponentModel.DataAnnotations;

namespace Domain.Shopping
{
    public sealed class Order
    {
        [Key]
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public int ShipperId { get; set; }
        public Shipper Shipper { get; set; } = null!;
        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!; //NOT NULLABLE

        //an order can have multiple order details - or line items
        public List<LineItem> OrderDetails { get; set; } = new List<LineItem>();

    }
}
