using TechXpress_Api.DTOs.Product;
using TechXPress_Api.DTOs.Product;
using TechXPress_Api.Models;

namespace TechXPress_Api.Mappers
{
    public static class ProductMappers
    {
        public static ProductDTO ToProductDto(this Product productModel)
        {
            return new ProductDTO
            {
                ProductID = productModel.ProductID,
                Name = productModel.Name,
                Description = productModel.Description,
                Price = productModel.Price,
                Quantity = productModel.Quantity,
                Image = productModel.Image,
                CategoryID = productModel.CategoryID,
                CategoryName = productModel.Category?.Name
            };
        }

        public static Product ToProductFromCreateDto(this CreateProductDTO productDto)
        {
            return new Product
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                Quantity = productDto.Quantity,
                Image = productDto.Image,
                CategoryID = productDto.CategoryID
            };
        }
    }
}