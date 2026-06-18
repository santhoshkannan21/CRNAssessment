using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<Product?> GetProductWithItemsAsync(int id);
        Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedProductsWithItemsAsync(int pageNumber, int pageSize);
    }
}
