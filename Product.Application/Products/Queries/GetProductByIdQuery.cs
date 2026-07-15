using MediatR;
using Product.Application.Products.DTOs;

namespace Product.Application.Products.Queries
{
    public class GetProductByIdQuery : IRequest<ProductResponseDto>
    {
        public int ProductId { get; set; }
    }
}
