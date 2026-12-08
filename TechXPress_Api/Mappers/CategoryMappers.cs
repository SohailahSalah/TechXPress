using TechXpress_Api.DTOs.Category;
using TechXPress_Api.DTOs.Category;
using TechXPress_Api.Models;

namespace TechXPress_Api.Mappers
{
    public static class CategoryMappers
    {
        public static CategoryDTO ToCategoryDto(this Category categoryModel)
        {
            return new CategoryDTO
            {
                CategoryID = categoryModel.CategoryID,
                Name = categoryModel.Name,
                Description = categoryModel.Description
            };
        }

        public static Category ToCategoryFromCreateDto(this CreateCategoryDTO categoryDto)
        {
            return new Category
            {
                Name = categoryDto.Name,
                Description = categoryDto.Description
            };
        }
    }
}