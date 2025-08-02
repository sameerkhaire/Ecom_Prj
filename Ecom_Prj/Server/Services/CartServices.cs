using Ecom_Prj.Server.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom_Prj.Server.Services
{
    public class CartServices : ICartServices
    {
        private readonly AppDbContext _dbContext;
        public CartServices(AppDbContext appDbContext)
        {
            _dbContext = appDbContext;
        }
        public async Task<ServiceResponse<List<CartProductResponse>>> GetProducts(List<CartItem> cartItems)
        {
            var result = new ServiceResponse<List<CartProductResponse>> { Data = new List<CartProductResponse>() };
            foreach (var cartItem in cartItems)
            {
                var prds = await _dbContext.Products.Where(x => x.Id == cartItem.ProductId).FirstOrDefaultAsync();
                if(prds == null) continue;
                var prdvariants= await _dbContext.productVariants.Where(x=>x.ProductId==cartItem.ProductId && x.ProductTypeId==cartItem.ProductTypeId).Include(x=>x.ProductType).FirstOrDefaultAsync();
                if(prdvariants==null) continue;
                var cartproduct = new CartProductResponse
                {
                    ProductId = prds.Id,
                    Title=prds.Title,
                    ProductTypeId = prdvariants.ProductTypeId,
                    ProductType=prdvariants.ProductType.Name,
                    ImageUrl = prds.ImageUrl,
                    Price=prdvariants.Price,
                    Quantity= cartItem.Quantity
                };
                result.Data.Add(cartproduct);
            }
            return result;
        }
    }
}
