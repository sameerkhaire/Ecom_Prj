namespace Ecom_Prj.Server.Services
{
    public interface ICartServices
    {
        Task<ServiceResponse<List<CartProductResponse>>> GetProducts(List<CartItem> cartItems);
    }
}
