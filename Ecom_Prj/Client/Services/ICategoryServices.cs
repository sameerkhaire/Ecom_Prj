namespace Ecom_Prj.Client.Services
{
    public interface ICategoryServices
    {
        event Action OnChange;
        public Task<List<Category>> GetCategories();
    }
}
