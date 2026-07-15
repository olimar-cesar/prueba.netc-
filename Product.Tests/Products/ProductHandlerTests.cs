using FluentAssertions;
using Moq;
using Product.Application.Common.Interfaces;
using Product.Application.Products.Commands;
using Product.Application.Products.Queries;
using Product.Domain.Entities;

namespace Product.Tests.Products
{
    public class ProductHandlerTests
    {
        private readonly Mock<IProductRepository> _repositoryMock;
        private readonly Mock<IDiscountService> _discountServiceMock;
        private readonly Mock<IStatusCache> _statusCacheMock;

        public ProductHandlerTests()
        {
            _repositoryMock = new Mock<IProductRepository>();
            _discountServiceMock = new Mock<IDiscountService>();
            _statusCacheMock = new Mock<IStatusCache>();
        }

        [Fact]
        public async Task CreateProductCommandHandler_ShouldCreateProduct()
        {
            var command = new CreateProductCommand
            {
                Name = "Test Product",
                Price = 100,
                Stock = 10,
                Status = 1,
                Description = "A test product"
            };

            var product = new Product.Domain.Entities.Product
            {
                ProductId = 1,
                Name = "Test Product",
                Price = 100,
                Stock = 10,
                Status = ProductStatus.Active,
                Description = "A test product",
                CreatedDate = DateTime.UtcNow
            };

            _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Product.Domain.Entities.Product>())).ReturnsAsync(product);
            _discountServiceMock.Setup(d => d.GetDiscountAsync(1)).ReturnsAsync(10m);
            _statusCacheMock.Setup(s => s.GetStatusName(1)).Returns("Active");

            var handler = new CreateProductCommandHandler(_repositoryMock.Object, _discountServiceMock.Object, _statusCacheMock.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            result.Should().NotBeNull();
            result.Name.Should().Be("Test Product");
            result.Price.Should().Be(100);
            result.Discount.Should().Be(10);
            result.FinalPrice.Should().Be(90);
            result.StatusName.Should().Be("Active");
        }

        [Fact]
        public async Task GetProductByIdQueryHandler_ShouldThrowWhenProductNotFound()
        {
            _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ThrowsAsync(new KeyNotFoundException("Product was not found."));

            var handler = new GetProductByIdQueryHandler(_repositoryMock.Object, _discountServiceMock.Object, _statusCacheMock.Object);
            var query = new GetProductByIdQuery { ProductId = 999 };

            Func<Task> act = async () => await handler.Handle(query, CancellationToken.None);

            await act.Should().ThrowAsync<KeyNotFoundException>().WithMessage("Product was not found.");
        }

        [Fact]
        public async Task GetProductByIdQueryHandler_ShouldReturnCorrectFinalPrice()
        {
            var product = new Product.Domain.Entities.Product
            {
                ProductId = 1,
                Name = "Discounted Product",
                Price = 200,
                Stock = 5,
                Status = ProductStatus.Active,
                Description = "Test",
                CreatedDate = DateTime.UtcNow
            };

            _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
            _discountServiceMock.Setup(d => d.GetDiscountAsync(1)).ReturnsAsync(25m);
            _statusCacheMock.Setup(s => s.GetStatusName(1)).Returns("Active");

            var handler = new GetProductByIdQueryHandler(_repositoryMock.Object, _discountServiceMock.Object, _statusCacheMock.Object);
            var query = new GetProductByIdQuery { ProductId = 1 };

            var result = await handler.Handle(query, CancellationToken.None);

            result.FinalPrice.Should().Be(150);
        }

        [Fact]
        public async Task CreateProductCommandHandler_WithZeroDiscount_ShouldReturnPriceAsFinalPrice()
        {
            var command = new CreateProductCommand
            {
                Name = "No Discount",
                Price = 50,
                Stock = 3,
                Status = 0,
                Description = "No discount product"
            };

            var product = new Product.Domain.Entities.Product
            {
                ProductId = 2,
                Name = "No Discount",
                Price = 50,
                Stock = 3,
                Status = ProductStatus.Inactive,
                Description = "No discount product",
                CreatedDate = DateTime.UtcNow
            };

            _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Product.Domain.Entities.Product>())).ReturnsAsync(product);
            _discountServiceMock.Setup(d => d.GetDiscountAsync(2)).ReturnsAsync(0m);
            _statusCacheMock.Setup(s => s.GetStatusName(0)).Returns("Inactive");

            var handler = new CreateProductCommandHandler(_repositoryMock.Object, _discountServiceMock.Object, _statusCacheMock.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            result.FinalPrice.Should().Be(50);
            result.Discount.Should().Be(0);
            result.StatusName.Should().Be("Inactive");
        }

        [Fact]
        public async Task UpdateProductCommandHandler_ShouldUpdateAndReturnCorrectData()
        {
            var existing = new Product.Domain.Entities.Product
            {
                ProductId = 1,
                Name = "Old Name",
                Price = 100,
                Stock = 5,
                Status = ProductStatus.Inactive,
                Description = "Old description",
                CreatedDate = DateTime.UtcNow
            };

            var command = new UpdateProductCommand
            {
                ProductId = 1,
                Name = "Updated Name",
                Price = 150,
                Stock = 10,
                Status = 1,
                Description = "Updated description"
            };

            var updated = new Product.Domain.Entities.Product
            {
                ProductId = 1,
                Name = "Updated Name",
                Price = 150,
                Stock = 10,
                Status = ProductStatus.Active,
                Description = "Updated description",
                CreatedDate = existing.CreatedDate
            };

            _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
            _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Product.Domain.Entities.Product>())).ReturnsAsync(updated);
            _discountServiceMock.Setup(d => d.GetDiscountAsync(1)).ReturnsAsync(15m);
            _statusCacheMock.Setup(s => s.GetStatusName(1)).Returns("Active");

            var handler = new UpdateProductCommandHandler(_repositoryMock.Object, _discountServiceMock.Object, _statusCacheMock.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            result.Name.Should().Be("Updated Name");
            result.Price.Should().Be(150);
            result.Discount.Should().Be(15);
            result.FinalPrice.Should().Be(127.5m);
            result.StatusName.Should().Be("Active");
        }
    }
}
