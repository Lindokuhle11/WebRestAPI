using WebRestAPI.Application.DTOs.ProductsDTOs;

namespace WebRestAPI.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();

        Task<ProductResponseDto?> GetProductByIdAsync(int id);

        Task<IEnumerable<ProductResponseDto>?> GetProductsByUserIdAsync(int userId);

        Task<ProductResponseDto?> CreateProductAsync(CreateProductDto dto);

        Task<ProductResponseDto?> UpdateProductAsync(int id, UpdateProductDto dto);

        Task<bool> DeleteProductAsync(int id);
    }
}