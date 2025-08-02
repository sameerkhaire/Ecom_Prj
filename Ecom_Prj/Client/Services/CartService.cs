using Blazored.LocalStorage;
using System.Net.Http.Json;

namespace Ecom_Prj.Client.Services
{
    public class CartService : IcartService
    {
        private readonly ILocalStorageService _localStorageService;
        private readonly HttpClient _httpClient;
        public CartService(ILocalStorageService localStorageService, HttpClient httpClient)
        {
            _localStorageService = localStorageService;
            _httpClient = httpClient;
        }
        public event Action OnChange;

        public async Task AddToCart(CartItem cartItem)
        {
            var cart = await _localStorageService.GetItemAsync<List<CartItem>>("cart");
            if (cart == null) { cart = new List<CartItem>(); }
            var sameItem=cart.Find(x=>x.ProductId == cartItem.ProductId && x.ProductTypeId==cartItem.ProductTypeId);
            if (sameItem == null)
            {
                cart.Add(cartItem);
            }
            else
            {
                sameItem.Quantity += cartItem.Quantity;
            }
            await _localStorageService.SetItemAsync("cart", cart);
            OnChange.Invoke();
        }

        public async Task<List<CartItem>> GetAllCartItem()
        {
            var cart = await _localStorageService.GetItemAsync<List<CartItem>>("cart");
            if(cart == null) { cart = new List<CartItem>(); }
            return cart;
        }

        public async Task<List<CartProductResponse>> GetCartProducts()
        {
            var cart = await _localStorageService.GetItemAsync<List<CartItem>>("cart");
            var respo = await _httpClient.PostAsJsonAsync("api/Cart/products",cart);
            var result = await respo.Content.ReadFromJsonAsync<ServiceResponse<List<CartProductResponse>>>();
            return result.Data;

        }

        public async Task RemoveProductFromCart(int ProductId, int ProductTypeId)
        {
            var cart = await _localStorageService.GetItemAsync<List<CartItem>>("cart");
            if (cart != null)
            {
                var cartitem=cart.Find(x=>x.ProductId == ProductId && x.ProductTypeId==ProductTypeId);
                if(cartitem != null )
                {
                    cart.Remove(cartitem);
                    await _localStorageService.SetItemAsync("cart", cart);
                    OnChange.Invoke();
                }
            }
            else
            {
                return;
            }
        }

        public async Task UpdateCartProductResponse(CartProductResponse cartProductResponse)
        {
            var cart = await _localStorageService.GetItemAsync<List<CartItem>>("cart");
            if(cart==null) { return; }
            var cartItem= cart.Find(x=>x.ProductId==cartProductResponse.ProductId);
            if(cartItem!=null)
            {
                cartItem.Quantity= cartProductResponse.Quantity;
                await _localStorageService.SetItemAsync("cart", cart);
                OnChange.Invoke();
            }

        }
    }
}
