namespace Product.Application.Common.Interfaces
{
    public interface IDiscountService
    {
        Task<decimal> GetDiscountAsync(int productId);
    }
}
