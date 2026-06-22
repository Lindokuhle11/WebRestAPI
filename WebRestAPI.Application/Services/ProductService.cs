using WebRestAPI.Application.DTOs.ProductsDTOs;
using WebRestAPI.Application.Interfaces.Repositories;
using WebRestAPI.Application.Interfaces.Services;
using WebRestAPI.Domain.Entities;

namespace WebRestAPI.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;

        public ProductService(
            IProductRepository productRepository,
            IUserRepository userRepository)
        {
            _productRepository = productRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllProductsAsync();

            return products.Select(product => new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                UserId = product.UserId,
                CreatedAt = product.CreatedAt
            });
        }

        public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);

            if (product == null)
            {
                return null;
            }

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                UserId = product.UserId,
                CreatedAt = product.CreatedAt
            };
        }

        public async Task<IEnumerable<ProductResponseDto>?> GetProductsByUserIdAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
            {
                return null;
            }

            var products = await _productRepository.GetProductsByUserIdAsync(userId);

            return products.Select(product => new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                UserId = product.UserId,
                CreatedAt = product.CreatedAt
            });
        }

        public async Task<ProductResponseDto?> CreateProductAsync(CreateProductDto dto)
        {
            var user = await _userRepository.GetUserByIdAsync(dto.UserId!.Value);

            if (user == null)
            {
                return null;
            }

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price!.Value,
                UserId = dto.UserId.Value,
                CreatedAt = DateTime.UtcNow
            };

            var createdProduct = await _productRepository.CreateProductAsync(product);

            return new ProductResponseDto
            {
                Id = createdProduct.Id,
                Name = createdProduct.Name,
                Description = createdProduct.Description,
                Price = createdProduct.Price,
                UserId = createdProduct.UserId,
                CreatedAt = createdProduct.CreatedAt
            };
        }

        public async Task<ProductResponseDto?> UpdateProductAsync(int id, UpdateProductDto dto)
        {
            var product = await _productRepository.GetProductByIdAsync(id);

            if (product == null)
            {
                return null;
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price!.Value;

            var updatedProduct = await _productRepository.UpdateProductAsync(product);

            if (updatedProduct == null)
            {
                return null;
            }

            return new ProductResponseDto
            {
                Id = updatedProduct.Id,
                Name = updatedProduct.Name,
                Description = updatedProduct.Description,
                Price = updatedProduct.Price,
                UserId = updatedProduct.UserId,
                CreatedAt = updatedProduct.CreatedAt
            };
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            return await _productRepository.DeleteProductAsync(id);
        }
    }
}