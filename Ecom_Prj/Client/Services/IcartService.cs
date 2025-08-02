namespace Ecom_Prj.Client.Services
{
    public interface IcartService
    {
        event Action OnChange;
        Task AddToCart(CartItem cartItem);  
        Task<List<CartItem>> GetAllCartItem();
        Task<List<CartProductResponse>> GetCartProducts();
        Task RemoveProductFromCart(int ProductId, int ProductTypeId);
        Task UpdateCartProductResponse(CartProductResponse cartProductResponse);
    }
}
