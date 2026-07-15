using MediatR;
using Product.Application.Products.DTOs;

namespace Product.Application.Products.Commands
{
    public class CreateProductCommand : IRequest<ProductResponseDto>
    {
        public string Name { get; set; } = string.Empty;
        public int Status { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
