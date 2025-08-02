
namespace Ecom_Prj.Client.Services
{
    public interface IEmailInterface
    {
        bool Send(string to, string subject, string body);
    }

    public class EmailService : IEmailInterface
    {
        private readonly IConfiguration configuration;

        public EmailService(IConfiguration Configuration)
        {
            configuration = Configuration;
        }

        public bool Send(string to, string subject, string body)
        {
            //Get settings from appsettings
            //var SmtpHost = configuration["SmtpHost"];
            //var SmtpPort = configuration["SmtpPort"];
            //var SmtpUserFriendlyName = configuration["SmtpUserFriendlyName"];
            //var SmtpUserEmailAddress = configuration["SmtpUserEmailAddress"];
            //var SmtpPass = configuration["SmtpPass"];
            //// create message
            //var email = new MimeMessage();
            //email.From.Add(new MailboxAddress(SmtpUserFriendlyName, SmtpUserEmailAddress));
            //email.To.Add(new MailboxAddress("Sam", to));
            //email.Subject = subject;
            //email.Body = new TextPart(TextFormat.Html) { Text = body };

            try
            {
                // send email
                //using var smtp = new SmtpClient();

                //smtp.Connect(SmtpHost, Int32.Parse(SmtpPort), SecureSocketOptions.StartTls);
                //smtp.Authenticate(SmtpUserEmailAddress, SmtpPass);
                //smtp.Send(email);
                //smtp.Disconnect(true);

                //return true;
                return true;
            }
            catch (TypeInitializationException ex)
            {
                Console.WriteLine($"Type initialization error: {ex.InnerException?.Message}");
                return false;
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.ToString());
                return false;
            }

        }
    }


}
