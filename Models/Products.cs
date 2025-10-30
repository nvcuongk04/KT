using System.ComponentModel.DataAnnotations;

namespace KT.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, MinLength(3)]
        public string? Name { get; set; }

        [Range(1, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public string? Description { get; set; }
    }
}
