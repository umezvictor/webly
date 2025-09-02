using System.ComponentModel.DataAnnotations;

namespace Domain.Shopping
{
    /// <summary>
    /// a shipper is responsible for delivering orders to customers
    /// </summary>
    public sealed class Shipper
    {
        [Key]
        public int ShipperId { get; set; }
        public string ShipperName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public List<Order> Orders { get; set; } = new List<Order>();


    }
}
