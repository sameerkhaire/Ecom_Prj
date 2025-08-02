using System.Net.Http.Json;

namespace Ecom_Prj.Client.Services
{
    public class ProductServices : IproductServices
    {
        private readonly HttpClient _httpClient;
        public ProductServices(HttpClient httpClient)
        {

            _httpClient = httpClient;

        }
        public List<Product> products { get; set; }=new List<Product>();
        public string Message { get; set; } = "Loading Products...";

        public event Action ProductChanged;
        public async Task<ServiceResponse<Product>> GetProductById(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<ServiceResponse<Product>>($"api/Products/{id}");
            return result;

        }

        public async Task GetProducts(string ?catUrl=null)
        {
            var result = catUrl==null?await _httpClient.GetFromJsonAsync<ServiceResponse<List<Product>>>("api/Products"): await _httpClient.GetFromJsonAsync<ServiceResponse<List<Product>>>($"api/Products/Categories/{catUrl}");
            if(result!=null && result.Data!=null)
            {
                products=result.Data;
            }
            ProductChanged.Invoke();

        }

        public async Task<List<string>> GetProductsSearchSuggestion(string searchText)
        {
            var result = await _httpClient.GetFromJsonAsync<ServiceResponse<List<string>>>($"api/Products/GetSuggestionProduct/{searchText}");
            return result.Data;
        }

        public async Task SearchProducts(string searchText)
        {
            var result = await _httpClient.GetFromJsonAsync<ServiceResponse<List<Product>>>($"api/Products/GetProductBySearch/{searchText}");
            if(result!= null && result.Data != null)
            {
                products=result.Data;
            }
            if (products.Count == 0) Message = "No products found....";
            ProductChanged?.Invoke();
        }
    }
}
