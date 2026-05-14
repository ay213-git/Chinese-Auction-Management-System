
using projectApi.Models;
using System.ComponentModel.DataAnnotations;


namespace EF_core.Models.DTO
{
    public class GiftDTO
    {
        public int? Id { get; set; }  // Allow null for new gifts
        [Required(ErrorMessage = "Gift name is required")]
        [RegularExpression(@"^[a-zA-Zא-ת ]+$", ErrorMessage = "Gift name must contain letters only")]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
        public Category? Category { get; set; }  // Optional Category

        [Range(10, 10000, ErrorMessage = "Card price must be a positive number and less than 100")]
        [Required(ErrorMessage = "Card price is required")]
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }

        [Required(ErrorMessage = "DonorId is required")]
        public int DonorId { get; set; }
    }
}
