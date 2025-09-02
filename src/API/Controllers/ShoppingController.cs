using Application.Abstractions.Data;
using Domain.Shopping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace Webly.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ShoppingController(IShoppingRepository shoppingRepository) : ControllerBase
    {

        [HttpGet("products")]
        [ProducesResponseType(typeof(Response<List<Product>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProducts()
        {
            var products = await shoppingRepository.GetAllProducts(CancellationToken.None);
            return Ok(new Response<List<Product>>(products, "successful"));
        }

        [HttpGet("product-orders")]
        [ProducesResponseType(typeof(Response<List<ProductOrderDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductOrders()
        {
            var productrders = await shoppingRepository.GetAllProductsAndLineItems(CancellationToken.None);
            return Ok(new Response<List<ProductOrderDto>>(productrders, "successful"));
        }

        [HttpGet("orders/total-item-prices")]
        [ProducesResponseType(typeof(Response<List<PriceOfItemsInOrdersDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTotalPriceOfAllItemsOrderedByCustomers()
        {
            var items = await shoppingRepository.GetTotalPriceOfAllItemsOrderedByCustomers(CancellationToken.None);
            return Ok(new Response<List<PriceOfItemsInOrdersDto>>(items, "successful"));
        }

        [HttpGet("order/total-item-prices")]
        [ProducesResponseType(typeof(Response<List<PriceOfItemsInOrdersDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTotalPriceOfEachItemInAnOrder()
        {
            var items = await shoppingRepository.GetTotalPriceOfEachItemInAnOrder(CancellationToken.None);
            return Ok(new Response<List<PriceOfItemsInOrdersDto>>(items, "successful"));
        }

        [HttpGet("order/total-price")]
        [ProducesResponseType(typeof(Response<OrderTotalPriceDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrderTotalPriceDto()
        {
            var items = await shoppingRepository.GetOrderTotalPriceDto(CancellationToken.None);
            return Ok(new Response<OrderTotalPriceDto>(items, "successful"));
        }
    }
}









