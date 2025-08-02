using Ecom_Prj.Server.Data;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Tracing;

namespace Ecom_Prj.Server.Services
{
    public class ProductServices : IProductServices
    {
        private readonly AppDbContext _context;
        public ProductServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<List<Product>>> GetProductByCategoryUrl(string catUrl)
        {
            var respo = new ServiceResponse<List<Product>>() { Data = await _context.Products.Where(x => x.Category.Url.ToLower().Equals(catUrl.ToLower())).Include(x=>x.Variants).ToListAsync() };
            return respo;
        }

        public async Task<ServiceResponse<Product>> GetProductById(int productId)
        {
          var respo= new ServiceResponse<Product>() { Data=await _context.Products.Include(x=>x.Variants).ThenInclude(x=>x.ProductType).FirstOrDefaultAsync(x=>x.Id==productId)};
            if (respo.Data == null)
            {
                respo.Success = false;
                respo.Message = "but, this product is not available";
            }
            return respo;
        }

        public async Task<ServiceResponse<List<Product>>> GetProductlistAsync()
        {
            var respo=new ServiceResponse<List<Product>>() { Data=await _context.Products.Include(x=>x.Variants).ToListAsync()};
            return respo;
        }

        public async Task<ServiceResponse<List<string>>> GetSuggestionProducts(string SearchText)
        {
            var products= await GetSearchProduct(SearchText);
            List<string> result=new List<string>();
            foreach (var product in products)
            {
                if(product.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(product.Title);
                }
                if (product.Description != null)
                {
                    var punction = product.Description.Where(char.IsPunctuation).Distinct().ToArray();
                    var words = product.Description.Split().Select(x => x.Trim(punction));
                    foreach(var word in words)
                    {
                        if(word.Contains(SearchText,StringComparison.OrdinalIgnoreCase) && !result.Contains(word))
                        {
                            result.Add(word);
                        }
                    }
                }
            }
            return new ServiceResponse<List<string>> { Data=result };
        }

        public async Task<ServiceResponse<List<Product>>> SearchProduct(string SearchText)
        {
            var respo = new ServiceResponse<List<Product>>()
            {
                Data = await GetSearchProduct(SearchText)
            };
            return respo;
        }
        public async Task<List<Product>> GetSearchProduct(string SearchText)
        {
            return await _context.Products.Where(x => x.Title.ToLower().Contains(SearchText) || x.Description.ToLower().Contains(SearchText)).Include(x => x.Variants).ToListAsync();
        }
    }
}
