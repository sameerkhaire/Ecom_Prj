global using Ecom_Prj.Shared;
using Blazored.LocalStorage;
using Ecom_Prj.Client;
using Ecom_Prj.Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddMudServices();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<IproductServices, ProductServices>();   
builder.Services.AddScoped<ICategoryServices, CategoryServices>();
builder.Services.AddScoped<IcartService, CartService>();
builder.Services.AddScoped<IEmailInterface,EmailService>();
await builder.Build().RunAsync();
