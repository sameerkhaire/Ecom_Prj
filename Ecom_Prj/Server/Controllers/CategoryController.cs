using Ecom_Prj.Server.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom_Prj.Server.Controllers
{
    [Route("api/Category")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryServices _categoryServices;
        public CategoryController(ICategoryServices categoryServices)
        {
            _categoryServices = categoryServices;   
        }
        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<Category>>>> GetAllCategory()
        {
            var data= await _categoryServices.GetCategories();
            return Ok(data);
        }
    }
}
