using Ecom_Prj.Client.Services;
using Ecom_Prj.Shared;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace Ecom_Prj.Client.Pages
{
    public partial class ProductComponent
    {
        double doubleValue;
        double data;
        protected override void OnInitialized()
        {
            prd.ProductChanged += StateHasChanged;
            data = 100.00;

        }
        public void Dispose()
        {
           prd.ProductChanged -= StateHasChanged;
        }
        private string GetProductPrice(Product product)
        {
            var variant = product.Variants;
            if (variant.Count==0) {return string.Empty; }
            if(variant.Count==1) { return $"${variant[0].Price}"; }
            decimal minprice = variant.Min(x => x.Price);
            return $"starting at {minprice}";
        }
    }
}
