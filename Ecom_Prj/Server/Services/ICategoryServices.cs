namespace Ecom_Prj.Server.Services
{
    public interface ICategoryServices
    {
        Task<ServiceResponse<List<Category>>> GetCategories();  
    }
}
