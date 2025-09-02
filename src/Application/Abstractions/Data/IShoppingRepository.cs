using Domain.Shopping;
using Shared;

namespace Application.Abstractions.Data
{
    public interface IShoppingRepository
    {
        Task<List<Product>> GetAllProducts(CancellationToken cancellationToken);
        Task<List<ProductOrderDto>> GetAllProductsAndLineItems(CancellationToken cancellationToken);
        Task<List<PriceOfItemsInOrdersDto>> GetTotalPriceOfAllItemsOrderedByCustomers(CancellationToken cancellationToken);
        Task<List<PriceOfItemsInOrdersDto>> GetTotalPriceOfEachItemInAnOrder(CancellationToken cancellationToken);
        Task<OrderTotalPriceDto> GetOrderTotalPriceDto(CancellationToken cancellationToken);
    }
}