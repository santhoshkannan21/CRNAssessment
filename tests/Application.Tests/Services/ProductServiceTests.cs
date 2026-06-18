using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Exceptions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _productService = new ProductService(_mockUnitOfWork.Object);
        }

        [Fact]
        public async Task GetProductByIdAsync_WhenProductExists_ReturnsProductDto()
        {
            // Arrange
            var productId = 1;
            var sampleProduct = new Product
            {
                Id = productId,
                ProductName = "Test Core Product",
                CreatedBy = "admin",
                CreatedOn = DateTime.UtcNow
            };

            _mockUnitOfWork.Setup(u => u.Products.GetProductWithItemsAsync(productId))
                .ReturnsAsync(sampleProduct);

            // Act
            var result = await _productService.GetProductByIdAsync(productId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Core Product", result.ProductName);
        }

        [Fact]
        public async Task GetProductByIdAsync_WhenProductDoesNotExist_ThrowsNotFoundException()
        {
            // Arrange
            var productId = 99;
            _mockUnitOfWork.Setup(u => u.Products.GetProductWithItemsAsync(productId))
                .ReturnsAsync((Product?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _productService.GetProductByIdAsync(productId));
        }
    }
}
