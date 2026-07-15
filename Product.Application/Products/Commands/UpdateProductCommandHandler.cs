using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Products.DTOs;
using Product.Domain.Entities;

namespace Product.Application.Products.Commands
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductResponseDto>
    {
        private readonly IProductRepository _repository;
        private readonly IDiscountService _discountService;
        private readonly IStatusCache _statusCache;

        public UpdateProductCommandHandler(
            IProductRepository repository,
            IDiscountService discountService,
            IStatusCache statusCache)
        {
            _repository = repository;
            _discountService = discountService;
            _statusCache = statusCache;
        }

        public async Task<ProductResponseDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.ProductId);

            existing.Name = request.Name;
            existing.Status = (ProductStatus)request.Status;
            existing.Stock = request.Stock;
            existing.Description = request.Description;
            existing.Price = request.Price;

            var updated = await _repository.UpdateAsync(existing);

            var discount = await _discountService.GetDiscountAsync(updated.ProductId);

            return new ProductResponseDto
            {
                ProductId = updated.ProductId,
                Name = updated.Name,
                Status = (int)updated.Status,
                StatusName = _statusCache.GetStatusName((int)updated.Status),
                Stock = updated.Stock,
                Description = updated.Description,
                Price = updated.Price,
                Discount = discount,
                FinalPrice = updated.CalculateFinalPrice(discount)
            };
        }
    }
}
