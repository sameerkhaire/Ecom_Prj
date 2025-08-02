using Ecom_Prj.Server.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom_Prj.Server.Controllers
{
    [Route("api/Cart")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartServices _cartService;
        public CartController(ICartServices cartServices)
        {
            _cartService = cartServices;
        }
        [HttpPost("products")]
        public async Task<ActionResult<ServiceResponse<List<CartProductResponse>>>> GetCartProducts([FromBody]List<CartItem> cartItems)
        {
            var result = await _cartService.GetProducts(cartItems);
            return Ok(result);
        }
    }
}
