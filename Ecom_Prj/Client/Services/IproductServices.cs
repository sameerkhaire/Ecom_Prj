namespace Ecom_Prj.Client.Services
{
    public interface IproductServices
    {
        event Action ProductChanged;
       List<Product> products { get; set; }
      Task GetProducts(string catUrl=null);
       string Message { get; set; }
       Task<ServiceResponse<Product>> GetProductById(int id);
        Task SearchProducts(string searchText);
        Task<List<string>> GetProductsSearchSuggestion(string searchText);
    }
}
