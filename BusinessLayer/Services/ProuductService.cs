using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using DataAccessLayer.Repositories.Interfaces;
using EcommerceManagement.BLL.Mappers;

namespace ECommerce.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;

        public ProductService(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _productRepo.GetAllAsync();
            return products.Select(ProductMapper.ToDto);
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            return product == null ? null : ProductMapper.ToDto(product);
        }

        public async Task AddAsync(ProductDto productDto)
        {
            if (string.IsNullOrWhiteSpace(productDto.Name))
                throw new ArgumentException("Product name cannot be empty");

            if (productDto.Price <= 0)
                throw new ArgumentException("Price must be greater than 0");

            var entity = ProductMapper.ToEntity(productDto);
            await _productRepo.AddAsync(entity);
        }

        public async Task UpdateAsync(ProductDto productDto)
        {
            var existing = await _productRepo.GetByIdAsync(productDto.Id);
            if (existing == null)
                throw new KeyNotFoundException("Product not found");

            existing.Name = productDto.Name;
            existing.Description = productDto.Description;
            existing.Price = productDto.Price;
            existing.CategoryId = productDto.CategoryId;
            existing.Photo = productDto.Photo;
            existing.Image = productDto.Image;
            existing.CreatedByUserId = productDto.CreatedByUserId;
            existing.CreatedDate = productDto.CreatedDate;

            await _productRepo.UpdateAsync(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _productRepo.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException("Product not found");

            await _productRepo.DeleteAsync(id);
        }
    }
}
