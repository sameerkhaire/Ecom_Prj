using Ecom_Prj.Server.Data;
using Ecom_Prj.Server.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecom_Prj.Server.Controllers
{
    [Route("api/Products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductServices _productService;
        public ProductsController(IProductServices productServices)
        {
            _productService = productServices;
        }
        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<Product>>>> GetAllProduct()
        {
            var data = await _productService.GetProductlistAsync();
           
            return Ok(data);
        }
        [HttpGet("{Id}")]
        public async Task<ActionResult<ServiceResponse<Product>>> GetProductById(int Id)
        {
            var data = await _productService.GetProductById(Id);
         
            return Ok(data);
        }
        [HttpGet("Categories/{Caturl}")]
        public async Task<ActionResult<ServiceResponse<List<Product>>>>GetProductByCategoryUrl(string Caturl)
        {
            var data= await _productService.GetProductByCategoryUrl(Caturl);
           
            return Ok(data);
        }
        [HttpGet("GetProductBySearch/{SearchText}")]
        public async Task<ActionResult<ServiceResponse<List<Product>>>> GetProductBySearch(string SearchText)
        {
            var data = await _productService.SearchProduct(SearchText);
            var respo = new ServiceResponse<List<Product>>() { Data = data.Data };
            return Ok(respo);
        }
        [HttpGet("GetSuggestionProduct/{SearchText}")]
        public async Task<ActionResult<ServiceResponse<List<string>>>> GetSuggestionProduct(string SearchText)
        {
            var data = await _productService.GetSuggestionProducts(SearchText);
            return Ok(data);
        }
    }
}
