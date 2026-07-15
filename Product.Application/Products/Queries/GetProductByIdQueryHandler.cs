using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Products.DTOs;

namespace Product.Application.Products.Queries
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductResponseDto>
    {
        private readonly IProductRepository _repository;
        private readonly IDiscountService _discountService;
        private readonly IStatusCache _statusCache;

        public GetProductByIdQueryHandler(
            IProductRepository repository,
            IDiscountService discountService,
            IStatusCache statusCache)
        {
            _repository = repository;
            _discountService = discountService;
            _statusCache = statusCache;
        }

        public async Task<ProductResponseDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.ProductId);

            var discount = await _discountService.GetDiscountAsync(product.ProductId);

            return new ProductResponseDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Status = (int)product.Status,
                StatusName = _statusCache.GetStatusName((int)product.Status),
                Stock = product.Stock,
                Description = product.Description,
                Price = product.Price,
                Discount = discount,
                FinalPrice = product.CalculateFinalPrice(discount)
            };
        }
    }
}
