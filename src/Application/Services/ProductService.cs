using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetProductWithItemsAsync(id);
            if (product == null)
                throw new NotFoundException(nameof(Product), id);

            return MapToDto(product);
        }

        public async Task<PagedResult<ProductDto>> GetPagedProductsAsync(int pageNumber, int pageSize)
        {
            var (products, totalCount) = await _unitOfWork.Products.GetPagedProductsWithItemsAsync(pageNumber, pageSize);

            return new PagedResult<ProductDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = products.Select(MapToDto).ToList()
            };
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto, string username)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                CreatedBy = username,
                CreatedOn = DateTime.UtcNow,
                Items = dto.Items.Select(i => new Item { Quantity = i.Quantity }).ToList()
            };

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.CompleteAsync();

            return MapToDto(product);
        }

        public async Task UpdateProductAsync(int id, CreateProductDto dto, string username)
        {
            var product = await _unitOfWork.Products.GetProductWithItemsAsync(id);
            if (product == null)
                throw new NotFoundException(nameof(Product), id);

            product.ProductName = dto.ProductName;
            product.ModifiedBy = username;
            product.ModifiedOn = DateTime.UtcNow;

            product.Items.Clear();
            product.Items = dto.Items.Select(i => new Item { Quantity = i.Quantity }).ToList();

            _unitOfWork.Products.Update(product);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                throw new NotFoundException(nameof(Product), id);

            _unitOfWork.Products.Remove(product);
            await _unitOfWork.CompleteAsync();
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                ProductName = product.ProductName,
                CreatedBy = product.CreatedBy,
                CreatedOn = product.CreatedOn,
                ModifiedBy = product.ModifiedBy,
                ModifiedOn = product.ModifiedOn,
                Items = product.Items.Select(i => new ItemDto
                {
                    Id = i.Id,
                    Quantity = i.Quantity
                }).ToList()
            };
        }
    }
}