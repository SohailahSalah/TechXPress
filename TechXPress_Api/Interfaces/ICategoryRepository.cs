using TechXpress_Api.DTOs.Category;
using TechXPress_Api.DTOs.Category;
using TechXPress_Api.Models;

namespace TechXPress_Api.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<Category> CreateAsync(Category categoryModel);
        Task<Category?> UpdateAsync(int id, UpdateCategoryDTO categoryDto);
        Task<Category?> DeleteAsync(int id);
        Task<bool> CategoryExistsAsync(int id);
    }
}