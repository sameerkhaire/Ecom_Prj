using System.Net.Http.Json;

namespace Ecom_Prj.Client.Services
{
    public class CategoryServices : ICategoryServices
    {
        private readonly HttpClient _httpClient;
        private List<Category> _categories;
        public event Action OnChange;
        public CategoryServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<Category>> GetCategories()
        {
            var result = await _httpClient.GetFromJsonAsync<ServiceResponse<List<Category>>>("api/Category");
            if(result!=null && result.Data != null)
            {
                _categories = result.Data;
            }
            return _categories;
        }
    }
}
