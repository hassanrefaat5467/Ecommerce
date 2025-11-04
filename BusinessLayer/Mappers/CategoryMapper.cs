using BusinessLayer.DTOs;
using EcommerceManagement.DAL.Entities;

public static class CategoryMapper
{
    // 1️⃣ Convert DTO to Entity
    public static Category ToEntity(CategoryDto dto)
    {
        if (dto == null) return null;

        return new Category
        {
            Id = dto.Id,
            Name = dto.Name
            
        };
    }

    // 2️⃣ Convert Entity to DTO
    public static CategoryDto ToDto(Category entity)
    {
        if (entity == null) return null;

        return new CategoryDto
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }
}
