using TechXpress_Api.DTOs.Product;
using TechXPress_Api.DTOs.Product;
using TechXPress_Api.Models;

namespace TechXPress_Api.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product productModel);
        Task<Product?> UpdateAsync(int id, UpdateProductDTO productDto);
        Task<Product?> DeleteAsync(int id);
        Task<bool> ProductExistsAsync(int id);
    }
}