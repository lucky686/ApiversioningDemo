using Asp.Versioning;

namespace ApiversioningDemo
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        [VisibleInApiVersion("2.0")]
        public string Sku { get; set; } = string.Empty;

        [VisibleInApiVersion("[1.0,2.0)")]
        public string LegacyCategory { get; set; } = string.Empty;
    }
}
