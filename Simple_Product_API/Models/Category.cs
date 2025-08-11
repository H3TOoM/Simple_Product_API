using System.Text.Json.Serialization;

namespace Simple_Product_API.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Product>? Products { get; set; } = new List<Product>();
    }
}
