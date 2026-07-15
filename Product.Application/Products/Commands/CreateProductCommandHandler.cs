using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Products.DTOs;
using Product.Domain.Entities;

namespace Product.Application.Products.Commands
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductResponseDto>
    {
        private readonly IProductRepository _repository;
        private readonly IDiscountService _discountService;
        private readonly IStatusCache _statusCache;

        public CreateProductCommandHandler(
            IProductRepository repository,
            IDiscountService discountService,
            IStatusCache statusCache)
        {
            _repository = repository;
            _discountService = discountService;
            _statusCache = statusCache;
        }

        public async Task<ProductResponseDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product.Domain.Entities.Product
            {
                Name = request.Name,
                Status = (ProductStatus)request.Status,
                Stock = request.Stock,
                Description = request.Description,
                Price = request.Price,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.CreateAsync(product);

            var discount = await _discountService.GetDiscountAsync(created.ProductId);

            return new ProductResponseDto
            {
                ProductId = created.ProductId,
                Name = created.Name,
                Status = (int)created.Status,
                StatusName = _statusCache.GetStatusName((int)created.Status),
                Stock = created.Stock,
                Description = created.Description,
                Price = created.Price,
                Discount = discount,
                FinalPrice = created.CalculateFinalPrice(discount)
            };
        }
    }
}
