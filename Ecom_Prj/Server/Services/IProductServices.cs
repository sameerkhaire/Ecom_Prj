namespace Ecom_Prj.Server.Services
{
    public interface IProductServices
    {
        Task<ServiceResponse<List<Product>>> GetProductlistAsync();
        Task<ServiceResponse<Product>> GetProductById(int productId);
        Task<ServiceResponse<List<Product>>> GetProductByCategoryUrl(string catUrl);
        Task<ServiceResponse<List<Product>>> SearchProduct(string SearchText);
        Task<ServiceResponse<List<string>>> GetSuggestionProducts(string SearchText);
    }
}
