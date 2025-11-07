using BusinessLayer.DTOs;
using DataAccessLayer.Entities;
using ECommerce.DAL.Entities;
using EcommerceManagement.BLL.DTOs;

namespace EcommerceManagement.BLL.Mappers
{
    public static class ProductMapper
    {
        public static ProductDto ToDto(Product product)
        {
            // assume product != null when called by services
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                CategoryId = product.CategoryId,
                Image = product.Image,
                Photo = product.Photo,
                CategoryName = product.Category?.Name,
                CreatedByUserId = product.CreatedByUserId,
                CreatedDate = product.CreatedDate
            };
        }

        public static Product ToEntity(ProductDto dto)
        {
            // ensure Image is never null to satisfy DB constraint
            var imageValue = dto.Image ?? dto.Photo ?? "/images/placeholder.png";

            return new Product
            {
                Id = dto.Id,
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                CategoryId = dto.CategoryId,
                Image = imageValue,
                Photo = dto.Photo ?? dto.Image, // Ensure Photo is set from ImageFile if available
                CreatedByUserId = dto.CreatedByUserId,
                // Fix: If CreatedDate is not set (MinValue), use DateTime.Now
                CreatedDate = dto.CreatedDate == DateTime.MinValue ? DateTime.Now : dto.CreatedDate
            };
        }
    }
}
