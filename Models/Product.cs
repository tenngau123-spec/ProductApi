using System.ComponentModel.DataAnnotations;

namespace quanlySP2.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required, MinLength(3)]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng không được âm")]
        public int Stock { get; set; }

        public string? Description { get; set; }
    }
}
