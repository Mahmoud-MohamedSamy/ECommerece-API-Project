using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs
{
    public class BasketDto
    {
        [Required]
        public string Id { get; set; } = default!;

        public ICollection<BasketItemDto> Items { get; set; } = [];
    }
}
