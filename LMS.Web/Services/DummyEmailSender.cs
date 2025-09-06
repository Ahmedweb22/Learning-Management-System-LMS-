using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace LMS.Web.Services
{
    public class DummyEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
           
            Console.WriteLine($"[DummyEmailSender] Email: {email}, Subject: {subject}");
            return Task.CompletedTask;
        }
    }
}
