using System.Runtime.CompilerServices;

namespace Ecom_Prj.Client.Pages
{
    public partial class ListCategories
    {
        private List<Category> _categories=new List<Category>();
        

        protected override async Task OnInitializedAsync()
        {
            _categories = await _CategoryServices.GetCategories();
        }
    }
}
