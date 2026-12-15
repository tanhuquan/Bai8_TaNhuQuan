using System.ComponentModel.DataAnnotations;

namespace Bai8_TaNhuQuan.Models
{
    public class Category
    {
        [Key]
        public int id { get; set; }
        public string? name { get; set; }
        public List<Product>? products { get; set; }

    }
}
