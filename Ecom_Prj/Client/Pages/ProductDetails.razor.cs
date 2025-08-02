using Microsoft.AspNetCore.Components;

namespace Ecom_Prj.Client.Pages
{
    public partial class ProductDetails
    {
        Product? products = null;
        public string message { get; set; }=string.Empty;
        [Parameter]
        public int Id { get; set; }
        private int currentTypeId { get; set; }
        protected override async Task OnParametersSetAsync()
        {
            message = "Loading products......";
            var result = await prdserv.GetProductById(Id);
            if (!result.Success)
            {
               message=result.Message;
            }
            else
            {
               products= result.Data;
                if (products?.Variants.Count > 0)
                {
                    currentTypeId = products.Variants[0].ProductTypeId;
                }
            }
            GetSelectedVariant();
        }
        private ProductVariant GetSelectedVariant()
        {
            var  variant = products?.Variants.FirstOrDefault(x => x.ProductTypeId == currentTypeId);
            return variant;
        }
        public async Task AddToCart()
        {
            var ProductVariant= GetSelectedVariant();
            var cartItem = new CartItem
            {
                ProductId=ProductVariant.ProductId,
                ProductTypeId=ProductVariant.ProductTypeId
            };
            await cartserv.AddToCart(cartItem);
        }
    }
}
