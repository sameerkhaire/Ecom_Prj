using Ecom_Prj.Server.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom_Prj.Server.Services
{
    public class CategoryServices : ICategoryServices
    {
        private readonly AppDbContext _appDbContext;
        public CategoryServices(AppDbContext appDbContext) { _appDbContext = appDbContext; }
        public async Task<ServiceResponse<List<Category>>> GetCategories()
        {
            var result= await _appDbContext.Categories.ToListAsync();
            return new ServiceResponse<List<Category>>() { Data = result };
        }
    }
}
