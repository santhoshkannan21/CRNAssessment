using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto> GetProductByIdAsync(int id);
        Task<PagedResult<ProductDto>> GetPagedProductsAsync(int pageNumber, int pageSize);
        Task<ProductDto> CreateProductAsync(CreateProductDto dto, string username);
        Task UpdateProductAsync(int id, CreateProductDto dto, string username);
        Task DeleteProductAsync(int id);
    }
}
