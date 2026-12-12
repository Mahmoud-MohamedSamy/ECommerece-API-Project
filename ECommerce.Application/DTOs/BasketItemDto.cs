using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs
{
    public class BasketItemDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = default!;

        [Required]
        public string PictureUrl { get; set; } = default!;

        [Range(0.01, 1000000000)]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
