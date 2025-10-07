using System.Threading.Tasks;
using EmailServices.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EmailServices.Controllers
{
    public class SendController : Controller
    {
        private readonly IEmailSender _emailSender;

        public SendController(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }
        public async Task<IActionResult> Index()
        {
            var receiver = "mdsaziburrahman440@gmail.com";
            var subject = "Test Email Subject";
            var body = "This is a test email body.";
            await _emailSender.SendEmailAsync(receiver, subject, body);

            return View();
        }
    }
}
