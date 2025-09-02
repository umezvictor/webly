using System.ComponentModel.DataAnnotations;

namespace Domain.Shopping
{
    /// <summary>
    /// a supplier provides products only
    /// </summary>
    public sealed class Supplier
    {
        [Key]
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string ContactName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public List<Product> Products { get; set; } = new List<Product>();

    }
}
