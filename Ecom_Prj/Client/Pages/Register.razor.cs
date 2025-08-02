namespace Ecom_Prj.Client.Pages
{
    public partial class Register
    {
        UserRegister register=new UserRegister();
        void HandlRegister()
        {
            Console.WriteLine("register SuccessFully!!"+$"{register.EmailId }");
        }
    }
}
