namespace Ecom_Prj.Client.Services
{
    public class ReminderService:IReminderService
    {
        private readonly IConfiguration _configuration;
        public ReminderService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string connectionId = "Default";
    }
}
