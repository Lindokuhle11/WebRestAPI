using System.ComponentModel.DataAnnotations;

namespace WebRestAPI.Application.DTOs.ProductsDTOs
{
    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public decimal? Price { get; set; }

        [Required]
        public int? UserId { get; set; }
    }

    public class UpdateProductDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public decimal? Price { get; set; }
    }

    //reading product information to client
    public class ProductResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}