using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Tests.Repositories
{
    public class ProductRepositoryTests
    {
        private async Task<ApplicationDbContext> GetDbContextAsync()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);
            await context.Database.EnsureCreatedAsync();
            return context;
        }

        [Fact]
        public async Task GetPagedProductsWithItemsAsync_ReturnsCorrectSliceAndTotalCount()
        {
            // Arrange
            using var context = await GetDbContextAsync();
            context.Products.Add(new Product { ProductName = "Product A", CreatedBy = "System", CreatedOn = DateTime.UtcNow });
            context.Products.Add(new Product { ProductName = "Product B", CreatedBy = "System", CreatedOn = DateTime.UtcNow });
            context.Products.Add(new Product { ProductName = "Product C", CreatedBy = "System", CreatedOn = DateTime.UtcNow });
            await context.SaveChangesAsync();

            var repository = new ProductRepository(context);

            // Act: Request page 1 with a slice size of 2
            var (items, totalCount) = await repository.GetPagedProductsWithItemsAsync(pageNumber: 1, pageSize: 2);

            // Assert
            Assert.Equal(3, totalCount); // Total items available in DB
            Assert.Equal(2, ((System.Collections.Generic.List<Product>)items).Count); // Selected slice count
        }
    }
}
